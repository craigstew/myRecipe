'use client';

import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useEffect, useRef, useState, type FormEvent } from 'react';
import { useAuth } from '@/app/hooks/useAuth';
import { getSession } from '@/app/lib/session';

interface IngredientRow {
  id: number;
  ingredient: string;
  amount: string;
  unit: string;
}

const categories = [
  'Beef',
  'Breakfast',
  'Chicken',
  'Dessert',
  'Goat',
  'Lamb',
  'Miscellaneous',
  'Pasta',
  'Pork',
  'Seafood',
  'Side',
  'Starter',
  'Vegan',
  'Vegetarian',
];

const countries = [
  'American',
  'British',
  'Canadian',
  'Chinese',
  'Croatian',
  'Dutch',
  'Egyptian',
  'Filipino',
  'French',
  'Greek',
  'Indian',
  'Irish',
  'Italian',
  'Jamaican',
  'Japanese',
  'Kenyan',
  'Malaysian',
  'Mexican',
  'Moroccan',
  'Polish',
  'Portuguese',
  'Russian',
  'Spanish',
  'Thai',
  'Tunisian',
  'Turkish',
  'Vietnamese',
];

const unitGroups = [
  { label: 'Weight', units: ['mg', 'g', 'kg', 'oz', 'lb'] },
  { label: 'Volume', units: ['ml', 'l', 'tsp', 'tbsp', 'cup', 'fl oz', 'pint', 'quart'] },
  { label: 'Count', units: ['piece', 'whole', 'clove', 'slice', 'fillet', 'jar'] },
  { label: 'Cooking', units: ['pinch', 'dash', 'handful', 'bunch', 'can', 'packet'] },
];

function RequiredMark() {
  return <span aria-hidden="true" className="text-[#922d23]">*</span>;
}

function getValidationDetails(responseBody: string) {
  try {
    const body: unknown = JSON.parse(responseBody);
    if (typeof body !== 'object' || body === null || !('errors' in body)) {
      return null;
    }

    const errors = body.errors;
    if (typeof errors !== 'object' || errors === null) {
      return null;
    }

    const messages = Object.entries(errors).flatMap(([field, fieldErrors]) =>
      Array.isArray(fieldErrors)
        ? fieldErrors
            .filter((message): message is string => typeof message === 'string')
            .map((message) => `${field}: ${message}`)
        : [],
    );

    return messages.length > 0 ? messages.join(' ') : null;
  } catch {
    return null;
  }
}

interface ExistingRecipe {
  mealName: string;
  mealCategory: string;
  mealCountry: string;
  strInstructions: string;
  strMealThumb: string;
  ingredients: { name: string; amount: number; unit: string }[];
}

export default function RecipeForm({ recipeId }: { recipeId?: string }) {
  const router = useRouter();
  const { user, isLoading } = useAuth();
  const nextIngredientId = useRef(1);
  const [ingredients, setIngredients] = useState<IngredientRow[]>([
    { id: 0, ingredient: '', amount: '', unit: '' },
  ]);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [message, setMessage] = useState<{ type: 'error'; text: string } | null>(null);
  const [existingRecipe, setExistingRecipe] = useState<ExistingRecipe | null>(null);
  const [editLoadStatus, setEditLoadStatus] = useState<
    'loading' | 'ready' | 'signed-out' | 'not-found' | 'error'
  >(recipeId ? 'loading' : 'ready');

  useEffect(() => {
    const id = recipeId ?? '';
    if (id.length === 0) return;

    const controller = new AbortController();

    async function loadRecipe() {
      const session = getSession();
      if (!session) {
        setEditLoadStatus('signed-out');
        return;
      }

      try {
        const response = await fetch(
          `/api/recipes/manage/${encodeURIComponent(id)}?userId=${encodeURIComponent(session.user.userId)}`,
          {
            headers: { Authorization: `Bearer ${session.bearerToken}` },
            cache: 'no-store',
            signal: controller.signal,
          },
        );

        if (response.status === 401) {
          setEditLoadStatus('signed-out');
          return;
        }
        if (response.status === 404) {
          setEditLoadStatus('not-found');
          return;
        }
        if (!response.ok) {
          throw new Error(`Recipe API returned ${response.status}`);
        }

        const recipe: ExistingRecipe = await response.json();
        if (controller.signal.aborted) return;

        setExistingRecipe(recipe);
        const loadedIngredients = recipe.ingredients.map((ingredient, index) => ({
          id: index,
          ingredient: ingredient.name,
          amount: String(ingredient.amount),
          unit: ingredient.unit,
        }));
        setIngredients(
          loadedIngredients.length > 0
            ? loadedIngredients
            : [{ id: 0, ingredient: '', amount: '', unit: '' }],
        );
        nextIngredientId.current = loadedIngredients.length;
        setEditLoadStatus('ready');
      } catch {
        if (!controller.signal.aborted) setEditLoadStatus('error');
      }
    }

    loadRecipe();
    return () => controller.abort();
  }, [recipeId]);

  function updateIngredient(index: number, field: keyof IngredientRow, value: string) {
    setIngredients((current) =>
      current.map((row, rowIndex) =>
        rowIndex === index ? { ...row, [field]: value } : row,
      ),
    );
  }

  async function createRecipe(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setIsSubmitting(true);
    setMessage(null);

    try {
      const session = getSession();
      if (!session) {
        setMessage({ type: 'error', text: 'Your session has expired. Please log in again.' });
        return;
      }

      const formData = new FormData(event.currentTarget);
      const imageUrl = String(formData.get('imageUrl') ?? '').trim();
      const response = await fetch(
        recipeId
          ? `/api/recipes/manage/${encodeURIComponent(recipeId)}?userId=${encodeURIComponent(session.user.userId)}`
          : '/api/recipes/create',
        {
        method: recipeId ? 'PATCH' : 'POST',
        headers: {
          Authorization: `Bearer ${session.bearerToken}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          mealName: String(formData.get('mealName') ?? '').trim(),
          mealCategory: String(formData.get('mealCategory') ?? '').trim(),
          mealCountry: String(formData.get('mealCountry') ?? '').trim(),
          strInstructions: String(formData.get('instructions') ?? '').trim(),
          ...(imageUrl ? { strMealThumb: imageUrl } : {}),
          ingredients: ingredients.map((row) => ({
            name: row.ingredient.trim(),
            amount: Number(row.amount),
            unit: row.unit,
          })),
        }),
        },
      );

      if (response.status === 401) {
        setMessage({ type: 'error', text: 'Your session has expired. Please log in again.' });
        return;
      }
      if (!response.ok) {
        const responseBody = await response.text();
        const validationDetails =
          response.status === 400 ? getValidationDetails(responseBody) : null;
        setMessage({
          type: 'error',
          text: validationDetails
            ? `Please check the recipe details: ${validationDetails}`
            : `Couldn’t ${recipeId ? 'save' : 'create'} the recipe (server returned ${response.status}).`,
        });
        return;
      }

      router.replace(recipeId ? `/my-recipes/${encodeURIComponent(recipeId)}` : '/me?tab=my-recipes');
    } catch {
      setMessage({
        type: 'error',
        text: `Couldn’t connect to ${recipeId ? 'save' : 'create'} your recipe. Please try again.`,
      });
    } finally {
      setIsSubmitting(false);
    }
  }

  if (isLoading) {
    return <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12">Loading…</main>;
  }

  if (!user) {
    return (
      <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12">
        <p>
          Please <Link className="font-semibold underline" href="/login">log in</Link> to
          {recipeId ? ' edit' : ' create'} a recipe.
        </p>
      </main>
    );
  }

  if (recipeId && editLoadStatus === 'loading') {
    return <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12" role="status">Loading recipe…</main>;
  }

  if (recipeId && editLoadStatus !== 'ready') {
    const message = editLoadStatus === 'signed-out'
      ? 'Your session expired. Please log in again.'
      : editLoadStatus === 'not-found'
        ? 'This recipe could not be found.'
        : 'Couldn’t load this recipe to edit it.';

    return (
      <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-12">
        <p role="alert">{message}</p>
        <Link
          href={recipeId ? `/my-recipes/${encodeURIComponent(recipeId)}` : '/me?tab=my-recipes'}
          className="mt-4 inline-block font-semibold text-[#146657] underline"
        >
          Back
        </Link>
      </main>
    );
  }

  return (
    <main className="mx-auto w-full max-w-4xl flex-1 px-5 py-10 sm:px-8 sm:py-14">
      <Link
        href={recipeId ? `/my-recipes/${encodeURIComponent(recipeId)}` : '/me?tab=my-recipes'}
        className="inline-flex min-h-11 items-center rounded-full border border-[#cbdcd3] px-4 text-sm font-semibold text-[#405e54] hover:bg-[#edf6f0] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#146657]"
      >
        ← {recipeId ? 'Recipe details' : 'My recipes'}
      </Link>
      <h1 className="mt-6 text-4xl font-bold tracking-tight text-[#172d29] sm:text-5xl">
        {recipeId ? 'Edit recipe' : 'Create a recipe'}
      </h1>
      <p className="mt-3 text-[#526962]">
        {recipeId ? 'Update the details and ingredients for your recipe.' : 'Add the details and ingredients for your recipe.'}
      </p>

      <form
        onSubmit={createRecipe}
        className="mt-8 space-y-6 rounded-3xl border border-[#dce7e1] bg-white p-5 sm:p-8"
      >
        <div className="grid gap-5 sm:grid-cols-2">
          <label className="grid gap-2 text-sm font-semibold text-[#405e54]">
            <span>Recipe name <RequiredMark /></span>
            <input
              name="mealName"
              required
              maxLength={120}
              defaultValue={existingRecipe?.mealName ?? ''}
              className="min-h-12 rounded-xl border border-[#cbdcd3] px-4 font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
            />
          </label>
          <label className="grid gap-2 text-sm font-semibold text-[#405e54]">
            <span>Category <RequiredMark /></span>
            <select
              name="mealCategory"
              required
              defaultValue={existingRecipe?.mealCategory ?? ''}
              className="min-h-12 rounded-xl border border-[#cbdcd3] bg-white px-4 font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
            >
              <option value="" disabled>Select a category</option>
              {categories.map((category) => <option key={category}>{category}</option>)}
            </select>
          </label>
          <label className="grid gap-2 text-sm font-semibold text-[#405e54]">
            <span>Country <RequiredMark /></span>
            <input
              name="mealCountry"
              required
              maxLength={80}
              defaultValue={existingRecipe?.mealCountry ?? ''}
              list="recipe-country-options"
              autoComplete="off"
              className="min-h-12 rounded-xl border border-[#cbdcd3] px-4 font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
            />
            <datalist id="recipe-country-options">
              {countries.map((country) => <option key={country} value={country} />)}
            </datalist>
          </label>
          <label className="grid gap-2 text-sm font-semibold text-[#405e54]">
            Image URL
            <input
              name="imageUrl"
              type="url"
              defaultValue={existingRecipe?.strMealThumb ?? ''}
              className="min-h-12 rounded-xl border border-[#cbdcd3] px-4 font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
            />
          </label>
        </div>

        <fieldset>
          <legend className="text-sm font-semibold text-[#405e54]">
            Ingredients <RequiredMark />
          </legend>
          <div className="mt-3 space-y-3">
            {ingredients.map((row, index) => (
              <div
                key={row.id}
                className="grid grid-cols-2 items-end gap-3 rounded-2xl border border-[#dce7e1] bg-white p-3 sm:grid-cols-[minmax(0,1fr)_7rem_10rem_auto] sm:p-4"
              >
                <label className="col-span-2 grid min-w-0 gap-1.5 text-xs font-semibold text-[#526962] sm:col-span-1">
                  <span>Ingredient name <RequiredMark /></span>
                  <input
                    required
                    maxLength={120}
                    value={row.ingredient}
                    onChange={(event) => updateIngredient(index, 'ingredient', event.target.value)}
                    placeholder="e.g. chicken breast"
                    className="min-h-11 min-w-0 rounded-lg border border-[#cbdcd3] bg-white px-3 text-sm font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
                  />
                </label>
                <label className="grid min-w-0 gap-1.5 text-xs font-semibold text-[#526962]">
                  <span>Amount <RequiredMark /></span>
                  <input
                    required
                    type="number"
                    inputMode="decimal"
                    min="0.001"
                    max="999999.999"
                    step="0.001"
                    value={row.amount}
                    onChange={(event) => updateIngredient(index, 'amount', event.target.value)}
                    placeholder="250"
                    className="min-h-11 min-w-0 rounded-lg border border-[#cbdcd3] bg-white px-3 text-sm font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
                  />
                </label>
                <label className="grid min-w-0 gap-1.5 text-xs font-semibold text-[#526962]">
                  <span>Unit <RequiredMark /></span>
                  <select
                    required
                    value={row.unit}
                    onChange={(event) => updateIngredient(index, 'unit', event.target.value)}
                    className="min-h-11 min-w-0 rounded-lg border border-[#cbdcd3] bg-white px-2 text-sm font-normal text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
                  >
                    <option value="" disabled>Unit</option>
                    {unitGroups.map((group) => (
                      <optgroup key={group.label} label={group.label}>
                        {group.units.map((unit) => <option key={unit}>{unit}</option>)}
                      </optgroup>
                    ))}
                  </select>
                </label>
                <div className="col-span-2 flex justify-end sm:col-span-1">
                  <button
                    type="button"
                    disabled={ingredients.length === 1}
                    aria-label={`Remove ingredient ${index + 1}`}
                    onClick={() =>
                      setIngredients((current) =>
                        current.filter((_, rowIndex) => rowIndex !== index),
                      )
                    }
                    className="min-h-10 min-w-10 cursor-pointer rounded-lg border border-[#dcbdb7] bg-white px-2 text-[#922d23] hover:bg-[#fff1ed] disabled:cursor-not-allowed disabled:opacity-40"
                  >
                    ×
                  </button>
                </div>
              </div>
            ))}
          </div>
          <button
            type="button"
            onClick={() =>
              setIngredients((current) => [
                ...current,
                {
                  id: nextIngredientId.current++,
                  ingredient: '',
                  amount: '',
                  unit: '',
                },
              ])
            }
            className="mt-3 min-h-11 cursor-pointer rounded-xl border border-[#cbdcd3] px-4 text-sm font-semibold text-[#164a3d] hover:bg-[#edf6f0]"
          >
            + Add ingredient
          </button>
        </fieldset>

        <label className="grid gap-2 text-sm font-semibold text-[#405e54]">
          <span>Instructions <RequiredMark /></span>
          <textarea
            name="instructions"
            required
            rows={7}
            defaultValue={existingRecipe?.strInstructions ?? ''}
            className="resize-y rounded-xl border border-[#cbdcd3] px-4 py-3 font-normal leading-relaxed text-[#172d29] outline-none focus:border-[#146657] focus:ring-2 focus:ring-[#146657]/20"
          />
        </label>

        {message && (
          <p
            role="alert"
            className="text-sm font-medium text-[#922d23]"
          >
            {message.text}
          </p>
        )}

        <div className="flex flex-wrap gap-3">
          <button
            type="submit"
            disabled={isSubmitting}
            className="min-h-12 cursor-pointer rounded-xl bg-[#164a3d] px-6 py-3 font-semibold text-white hover:bg-[#103b31] disabled:cursor-wait disabled:opacity-70"
          >
            {isSubmitting ? (recipeId ? 'Saving…' : 'Creating…') : (recipeId ? 'Save changes' : 'Create Recipe')}
          </button>
          <Link
            href={recipeId ? `/my-recipes/${encodeURIComponent(recipeId)}` : '/me?tab=my-recipes'}
            className="inline-flex min-h-12 items-center justify-center rounded-xl border border-[#cbdcd3] px-6 py-3 font-semibold text-[#405e54] hover:bg-[#edf6f0]"
          >
            Cancel
          </Link>
        </div>

      </form>
    </main>
  );
}