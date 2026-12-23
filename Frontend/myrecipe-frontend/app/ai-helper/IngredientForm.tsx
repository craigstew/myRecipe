import { motion } from 'motion/react';
import { useRef, useState } from 'react';
import { LuSend, LuX } from 'react-icons/lu';

const quickAdd = [
  ['🍗', 'Chicken'],
  ['🍚', 'Rice'],
  ['🍅', 'Tomato'],
  ['🥚', 'Eggs'],
  ['🥦', 'Broccoli'],
  ['🧀', 'Cheese'],
];

type IngredientFormProps = {
  previous: string[];
  started: boolean;
  pending: boolean;
  failed: boolean;
  onSend: (ingredients: string[]) => void;
};

export default function IngredientForm({ previous, started, pending, failed, onSend }: IngredientFormProps) {
  const [saved, setSaved] = useState(previous);
  const [draft, setDraft] = useState('');
  const input = useRef<HTMLTextAreaElement>(null);
  const typed = draft
    .split(/[,\n]/)
    .map((item) => item.trim().toLowerCase())
    .filter(Boolean);
  const ingredients = [...new Set([...saved, ...typed])];
  const overLimit = ingredients.length > 10;

  function toggleIngredient(name: string) {
    const next = ingredients.includes(name)
      ? ingredients.filter((item) => item !== name)
      : [...ingredients, name];
    setSaved(next);
    setDraft('');
    input.current?.focus();
  }

  return (
    <form
      className={started ? 'shrink-0 pt-3 pb-[max(1rem,env(safe-area-inset-bottom))]' : ''}
      onSubmit={(event) => {
        event.preventDefault();
        if (!pending && ingredients.length && !overLimit) onSend(ingredients);
      }}
    >
      <div className={`rounded-[1.65rem] border border-[#c7dcd1] bg-white shadow-[0_8px_34px_-14px_rgba(20,70,55,0.2)] transition-shadow focus-within:border-[#418873] focus-within:ring-3 focus-within:ring-[#d9eee5] ${started
        ? 'grid grid-cols-[minmax(0,1fr)_auto] items-center gap-2 p-2 pl-4 sm:p-3 sm:pl-5'
        : 'p-4 sm:p-5'
      }`}>
        {saved.length > 0 && (
          <div className={`flex gap-2 ${started ? 'col-span-2 overflow-x-auto pt-1' : 'mb-2 flex-wrap'}`}>
            {saved.map((name) => (
              <button
                key={name}
                type="button"
                aria-label={`Remove ${name}`}
                onClick={() => toggleIngredient(name)}
                className="inline-flex max-w-full shrink-0 cursor-pointer items-center gap-2 rounded-full bg-[#e1efe7] px-3 py-2 text-sm font-medium text-[#164a3d] hover:bg-[#cbded4]"
              >
                <span className="truncate">{name}</span>
                <LuX aria-hidden="true" className="shrink-0" />
              </button>
            ))}
          </div>
        )}
        <textarea
          ref={input}
          aria-label="Ingredients"
          aria-describedby="ingredient-count"
          aria-invalid={overLimit}
          rows={started ? 1 : 2}
          disabled={pending}
          value={draft}
          onChange={(event) => setDraft(event.target.value)}
          onKeyDown={(event) => {
            if (event.key === 'Enter' && !event.shiftKey && !event.nativeEvent.isComposing) {
              event.preventDefault();
              event.currentTarget.form?.requestSubmit();
            }
          }}
          placeholder={started ? (saved.length ? 'Add more ingredients…' : 'Enter ingredients…') : 'Enter ingredients, separated by commas…'}
          className="block w-full resize-none px-1 py-1 text-base leading-relaxed outline-none placeholder:text-[#697d76] sm:text-lg"
        />
        <div className={`flex items-center justify-between gap-3 ${started ? '' : 'mt-3'}`}>
          <p id="ingredient-count" className={`pl-1 text-sm tabular-nums ${overLimit ? 'text-[#922d23]' : 'text-[#52665d]'}`}>
            {ingredients.length}/10 {started ? <span className="sr-only">ingredients</span> : 'ingredients'}
          </p>
          <motion.button
            type="submit"
            whileTap={{ scale: 0.96 }}
            disabled={pending || !ingredients.length || overLimit}
            className={`inline-flex min-h-12 shrink-0 cursor-pointer items-center justify-center gap-2 rounded-full bg-[#146657] text-sm font-semibold text-white transition-colors hover:bg-[#104f43] disabled:cursor-default disabled:bg-[#466f65] sm:px-6 sm:text-base ${started ? 'min-w-12' : 'px-4'}`}
          >
            <span className={started ? 'sr-only sm:not-sr-only' : ''}>
              {failed ? 'Try again' : 'Find recipes'}
            </span>
            <LuSend aria-hidden="true" className="size-4" />
          </motion.button>
        </div>
      </div>
      {overLimit && <p role="alert" className="mt-3 text-sm text-[#922d23]">Please use no more than 10 ingredients.</p>}
      {!started && (
        <div className="mt-6 flex flex-wrap items-center justify-center gap-2">
          <span className="mr-1 w-full text-center text-sm font-medium text-[#52665d] sm:w-auto">Quick add</span>
          {quickAdd.map(([icon, name]) => {
            const selected = ingredients.includes(name.toLowerCase());
            return (
              <button
                key={name}
                type="button"
                aria-pressed={selected}
                onClick={() => toggleIngredient(name.toLowerCase())}
                disabled={!selected && ingredients.length >= 10}
                className="inline-flex min-h-11 cursor-pointer items-center gap-1.5 rounded-full border border-[#d6e4dd] bg-white px-3 text-sm font-medium text-[#254c41] hover:border-[#7aa798] disabled:cursor-default disabled:opacity-50 aria-pressed:border-[#7aa798] aria-pressed:bg-[#e1efe7]"
              >
                <span aria-hidden="true" className="text-base">{icon}</span>
                {name}
              </button>
            );
          })}
        </div>
      )}
    </form>
  );
}
