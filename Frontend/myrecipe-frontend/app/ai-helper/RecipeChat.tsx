'use client';

import { motion, MotionConfig } from 'motion/react';
import Image from 'next/image';
import { useEffect, useLayoutEffect, useRef, useState } from 'react';
import { LuArrowDown, LuLoaderCircle, LuRotateCcw } from 'react-icons/lu';
import HomeRecipeComponent from '../components/HomeRecipeComponent';
import type { Recipe } from '../recipes/recipeList';
import IngredientForm from './IngredientForm';

type Reply = {
  message: string;
  needsMoreIngredients: boolean;
  recipes: Recipe[];
};

type Turn = {
  ingredients: string[];
  reply?: Reply;
  failed?: boolean;
};

const slideIn = {
  initial: { opacity: 0, y: 8 },
  animate: { opacity: 1, y: 0 },
};

function ChatTurn({ ingredients, reply, failed }: Turn) {
  return (
    <div className="space-y-4">
      <motion.p
        {...slideIn}
        className="ml-auto w-fit max-w-[85%] rounded-3xl rounded-br-md bg-[#164a3d] px-5 py-3 text-white wrap-anywhere"
      >
        <span className="sr-only">You entered </span>
        {ingredients.join(', ')}
      </motion.p>
      <div className="flex items-start gap-3">
        <Image
          src="/recipe-helper.svg"
          alt=""
          width={52}
          height={40}
          className="mt-1 w-11 shrink-0"
        />
        <motion.div
          key={reply || failed ? 'reply' : 'loading'}
          {...slideIn}
          className="w-fit rounded-3xl rounded-tl-md border border-[#dce7e1] bg-white px-5 py-3 leading-relaxed wrap-anywhere"
        >
          <span className="sr-only">AI helper </span>
          {failed ? (
            <span role="alert">
              I couldn’t get recipe suggestions. Please try again.
            </span>
          ) : reply ? (
            reply.message ||
            (reply.recipes.length
              ? 'Here are your matches.'
              : 'Try adding another ingredient.')
          ) : (
            <span
              role="status"
              className="flex items-center gap-2 text-[#4b615a]"
            >
              <LuLoaderCircle
                aria-hidden="true"
                className="motion-safe:animate-spin"
              />
              Finding recipes…
            </span>
          )}
        </motion.div>
      </div>
      {reply && reply.recipes.length > 0 && (
        <ul
          aria-label="Suggested recipes"
          className="grid auto-cols-[80%] grid-flow-col snap-x snap-mandatory gap-4 overflow-x-auto pb-1 sm:grid-flow-row sm:grid-cols-3"
        >
          {reply.recipes.map((recipe, index) => (
            <motion.li
              key={recipe.id}
              {...slideIn}
              transition={{
                duration: 0.24,
                delay: 0.06 * (index + 1),
                ease: 'easeOut',
              }}
              className="min-w-0 snap-start"
            >
              <HomeRecipeComponent {...recipe} />
            </motion.li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default function RecipeChat() {
  const [history, setHistory] = useState<Turn[]>([]);
  const request = useRef<AbortController | null>(null);
  const log = useRef<HTMLDivElement>(null);
  const [showLatest, setShowLatest] = useState(false);
  const lastTurn = history.at(-1);
  const pending = Boolean(lastTurn && !lastTurn.reply && !lastTurn.failed);
  const keepIngredients =
    lastTurn?.failed || lastTurn?.reply?.needsMoreIngredients;

  useEffect(() => () => request.current?.abort(), []);

  // A reply replaces the loading bubble without changing the number of turns.
  useLayoutEffect(() => {
    const viewport = log.current;
    if (!viewport || showLatest) return;
    const followLatest = () => {
      viewport.scrollTop = viewport.scrollHeight - viewport.clientHeight;
    };
    followLatest();

    // Keep the latest reply in view when the keyboard or ingredient chips resize the chat.
    if (typeof ResizeObserver === 'undefined') return;
    const observer = new ResizeObserver(followLatest);
    observer.observe(viewport);
    return () => observer.disconnect();
  }, [lastTurn, showLatest]);

  function newChat() {
    request.current?.abort();
    setShowLatest(false);
    setHistory([]);
  }

  async function send(ingredients: string[]) {
    const controller = new AbortController();
    request.current = controller;
    // A retry replaces the failed exchange instead of duplicating it.
    const completed = lastTurn?.failed ? history.slice(0, -1) : history;
    setShowLatest(false);
    setHistory([...completed, { ingredients }]);

    try {
      const response = await fetch('/api/recipes/ai/suggest', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ ingredients }),
        signal: controller.signal,
      });
      if (!response.ok) throw new Error('Recipe suggestions unavailable');

      const reply: Reply = await response.json();
      if (!controller.signal.aborted) {
        setHistory([...completed, { ingredients, reply }]);
      }
    } catch {
      if (!controller.signal.aborted) {
        setHistory([...completed, { ingredients, failed: true }]);
      }
    }
  }

  return (
    <MotionConfig
      reducedMotion="user"
      transition={{ duration: 0.2, ease: 'easeOut' }}
    >
      <div
        className={
          lastTurn
            ? 'flex min-h-0 flex-1 flex-col [body:has(&)]:h-dvh'
            : 'my-auto py-8 sm:pb-20'
        }
      >
        {lastTurn ? (
          <header className="flex shrink-0 items-center justify-between gap-3 border-b border-[#dce7e1] py-2 sm:py-3">
            <h1 className="text-xl font-bold tracking-tight sm:text-2xl">
              AI Recipe Helper
            </h1>
            <button
              type="button"
              onClick={newChat}
              className="inline-flex min-h-11 cursor-pointer items-center gap-2 rounded-full px-3 text-sm font-semibold text-[#146657] hover:bg-[#e1efe7]"
            >
              <LuRotateCcw aria-hidden="true" />
              New chat
            </button>
          </header>
        ) : (
          <motion.div
            initial={{ opacity: 0.8, y: 6 }}
            animate={{ opacity: 1, y: 0 }}
            className="mb-8 text-center"
          >
            <Image
              src="/recipe-helper.svg"
              alt=""
              width={208}
              height={160}
              className="mx-auto mb-5 w-40 sm:w-52"
            />
            <h1 className="text-4xl font-bold tracking-[-0.045em] text-balance sm:text-[3.5rem] sm:leading-[1.1]">
              What’s in your kitchen?
            </h1>
            <p className="mt-3 leading-relaxed text-balance text-[#4b615a] sm:text-lg">
              Tell me what you have and I’ll suggest up to three recipes.
            </p>
          </motion.div>
        )}

        {lastTurn && (
          <div className="relative min-h-0 flex-1">
            <div
              ref={log}
              role="log"
              aria-label="Recipe conversation"
              tabIndex={0}
              onScroll={({ currentTarget }) => {
                const { scrollHeight, scrollTop, clientHeight } = currentTarget;
                setShowLatest(scrollHeight - scrollTop - clientHeight > 48);
              }}
              className="h-full space-y-7 overflow-y-auto overscroll-contain py-5 pr-1 [mask-image:linear-gradient(to_bottom,transparent,black_1rem)] focus-visible:outline-2 focus-visible:outline-[#146657]"
            >
              {history.map((turn, index) => (
                <ChatTurn
                  key={index}
                  {...turn}
                />
              ))}
            </div>
            {showLatest && (
              <motion.button
                {...slideIn}
                type="button"
                onClick={() => setShowLatest(false)}
                className="absolute bottom-2 left-1/2 inline-flex min-h-11 -translate-x-1/2 cursor-pointer items-center gap-2 rounded-full border border-[#cbdcd3] bg-white px-4 text-sm font-semibold text-[#164a3d] shadow-md hover:bg-[#edf6f0]"
              >
                <LuArrowDown aria-hidden="true" />
                Latest
              </motion.button>
            )}
          </div>
        )}

        <IngredientForm
          key={pending ? 'pending' : history.length}
          previous={keepIngredients ? lastTurn.ingredients : []}
          started={Boolean(lastTurn)}
          pending={pending}
          failed={Boolean(lastTurn?.failed)}
          onSend={send}
        />
      </div>
    </MotionConfig>
  );
}
