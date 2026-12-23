// @vitest-environment jsdom
import { afterEach, beforeEach, expect, it } from 'vitest';
import { act, cleanup, fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AiHelperPage from '@/app/ai-helper/page';
import { mapRecipes } from '@/app/recipes/recipeList';
import { meal, mockFetch } from './fixtures';

function matches() {
  return Response.json({
    message: 'Try this recipe.',
    needsMoreIngredients: false,
    recipes: mapRecipes([meal(42, 'Chicken congee')]),
  });
}

beforeEach(() => {
  render(<AiHelperPage />);
});

afterEach(cleanup);

it('combines quick picks and typed ingredients, then opens matches through the recipe cards', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch().mockResolvedValueOnce(matches());
  await user.click(screen.getByRole('button', { name: 'Chicken' }));
  await user.click(screen.getByRole('button', { name: 'Tomato' }));
  await user.click(screen.getByRole('button', { name: 'Remove tomato' }));
  await user.type(screen.getByRole('textbox'), ' Rice, CHICKEN, ,{Shift>}{Enter}{/Shift}garlic{Enter}');

  const link = await screen.findByRole('link', { name: 'View recipe for Chicken congee' });
  expect(link.getAttribute('href')).toBe('/recipes/42');
  expect(fetch).toHaveBeenCalledTimes(1);
  expect(fetch).toHaveBeenCalledWith('/api/recipes/ai/suggest', expect.objectContaining({
    method: 'POST',
    body: JSON.stringify({ ingredients: ['chicken', 'rice', 'garlic'] }),
  }));
  expect(screen.getByRole('textbox', { description: '0/10 ingredients' })).toBeTruthy();
});

it('keeps the input outside the scrollable conversation and follows the reply as it grows', async () => {
  const user = userEvent.setup();
  let finish: (response: Response) => void;
  mockFetch().mockReturnValueOnce(new Promise((resolve) => { finish = resolve; }));
  await user.type(screen.getByRole('textbox'), 'rice{Enter}');

  const log = screen.getByRole('log');
  const input = screen.getByRole<HTMLTextAreaElement>('textbox');
  expect(log.contains(input)).toBe(false);
  expect(input.disabled).toBe(true);
  Object.defineProperties(log, { clientHeight: { value: 300 }, scrollHeight: { value: 750 } });
  await act(async () => finish(matches()));
  expect(log.scrollTop).toBe(450);
  expect(screen.getByRole<HTMLTextAreaElement>('textbox').disabled).toBe(false);
});

it('preserves the reading position until Latest is pressed and follows the next request', async () => {
  const user = userEvent.setup();
  let finish: (response: Response) => void;
  mockFetch().mockResolvedValueOnce(matches())
    .mockReturnValueOnce(new Promise((resolve) => { finish = resolve; }))
    .mockResolvedValueOnce(matches());
  await user.type(screen.getByRole('textbox'), 'chicken{Enter}');
  await screen.findByText('Try this recipe.');
  const log = screen.getByRole('log');
  let height = 900;
  Object.defineProperties(log, { clientHeight: { value: 300 }, scrollHeight: { get: () => height } });
  await user.type(screen.getByRole('textbox'), 'rice{Enter}');
  expect(log.scrollTop).toBe(600);

  log.scrollTop = 150;
  fireEvent.scroll(log);
  height = 1200;
  await act(async () => finish(matches()));
  expect(log.scrollTop).toBe(150);
  await user.click(screen.getByRole('button', { name: 'Latest' }));
  expect(log.scrollTop).toBe(900);
  expect(screen.queryByRole('button', { name: 'Latest' })).toBeNull();

  height = 1500;
  await user.type(screen.getByRole('textbox'), 'garlic{Enter}');
  expect(log.scrollTop).toBe(1200);
});

it('keeps ingredients for follow-ups and lets the user remove them or reset the chat', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch()
    .mockResolvedValueOnce(Response.json({
      message: 'What else do you have?', needsMoreIngredients: true, recipes: [],
    }))
    .mockResolvedValueOnce(matches());

  await user.type(screen.getByRole('textbox'), 'chicken, salt{Enter}');
  await screen.findByText('What else do you have?');
  await user.click(screen.getByRole('button', { name: 'Remove salt' }));
  await user.type(screen.getByRole('textbox'), 'rice{Enter}');
  await screen.findByText('Try this recipe.');
  expect(JSON.parse(String(fetch.mock.calls[1][1]?.body))).toEqual({ ingredients: ['chicken', 'rice'] });
  expect(screen.getByText('What else do you have?')).toBeTruthy();

  await user.click(screen.getByRole('button', { name: 'New chat' }));
  expect(screen.queryByText('Try this recipe.')).toBeNull();
  expect(screen.getByText('0/10 ingredients')).toBeTruthy();
});

it('blocks empty and oversized requests, but accepts ten distinct ingredients', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch().mockResolvedValueOnce(matches());
  const input = screen.getByRole('textbox');
  await user.type(input, ' , , {Enter}');
  await user.type(input, 'salt,rice,pepper,peas,onion,beef,egg,oil,milk,corn,tomato{Enter}');
  expect(screen.getByRole('alert').textContent).toMatch(/10 ingredients/);
  expect(fetch).not.toHaveBeenCalled();
  await user.keyboard('{Backspace>6/}{Enter}');
  await screen.findByText('Try this recipe.');
  expect(fetch).toHaveBeenCalledTimes(1);
});

it('retries without losing ingredients or adding duplicate messages', async () => {
  const user = userEvent.setup();
  const fetch = mockFetch().mockResolvedValueOnce(new Response(null, { status: 502 }))
    .mockResolvedValueOnce(matches());
  await user.type(screen.getByRole('textbox'), 'rice{Enter}');
  await screen.findByRole('alert');
  await user.click(screen.getByRole('button', { name: 'Try again' }));
  await screen.findByText('Try this recipe.');
  expect(fetch.mock.calls[1][1]?.body).toEqual(fetch.mock.calls[0][1]?.body);
  expect(screen.queryByRole('alert')).toBeNull();
  expect(screen.getAllByText('rice')).toHaveLength(1);
});

it('cancels a pending request and ignores a late response after starting over', async () => {
  const user = userEvent.setup();
  let finish: (response: Response) => void;
  const fetch = mockFetch().mockReturnValueOnce(new Promise((resolve) => { finish = resolve; }));
  await user.type(screen.getByRole('textbox'), 'rice{Enter}');
  expect(screen.getByRole('status').textContent).toMatch(/Finding recipes/);
  await user.click(screen.getByRole('button', { name: 'New chat' }));
  expect(fetch.mock.calls[0][1]?.signal?.aborted).toBe(true);
  await act(async () => finish(matches()));
  expect(screen.queryByText('Try this recipe.')).toBeNull();
  expect(screen.getByText('0/10 ingredients')).toBeTruthy();
});
