'use client';

import { useState } from 'react';
import type { DeleteUserRecipeResult } from '@/app/lib/deleteUserRecipe';

export default function DeleteRecipeButton({
  title,
  onDelete,
  className,
}: {
  title: string;
  onDelete: () => Promise<DeleteUserRecipeResult>;
  className?: string;
}) {
  const [confirming, setConfirming] = useState(false);
  const [status, setStatus] = useState<'idle' | 'deleting' | 'error' | 'signed-out'>('idle');

  async function confirmDelete() {
    setStatus('deleting');
    try {
      const result = await onDelete();
      if (result === 'deleted' || result === 'not-found') return;
      setStatus('signed-out');
    } catch {
      setStatus('error');
    }
  }

  return (
    <div className={className ?? 'absolute top-3 right-3 z-10'}>
      {!confirming ? (
        <button
          type="button"
          aria-label={`Delete ${title}`}
          onClick={() => setConfirming(true)}
          className="inline-flex min-h-11 cursor-pointer items-center rounded-full bg-white px-4 text-sm font-semibold text-[#922d23] shadow-sm transition-colors hover:bg-[#fff1ed] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[#922d23]"
        >
          Delete
        </button>
      ) : (
        <div className="flex flex-wrap items-center justify-end gap-2 rounded-xl border border-[#ead6d2] bg-white p-2 shadow-lg">
          <span className="px-1 text-xs font-medium text-[#526962]">Delete this recipe?</span>
          <button
            type="button"
            disabled={status === 'deleting'}
            onClick={() => {
              setConfirming(false);
              setStatus('idle');
            }}
            className="min-h-9 cursor-pointer rounded-lg px-3 text-xs font-semibold text-[#405e54] hover:bg-[#edf6f0] disabled:opacity-50"
          >
            Cancel
          </button>
          <button
            type="button"
            disabled={status === 'deleting'}
            onClick={confirmDelete}
            className="min-h-9 cursor-pointer rounded-lg bg-[#922d23] px-3 text-xs font-semibold text-white hover:bg-[#76231c] disabled:cursor-wait disabled:opacity-60"
          >
            {status === 'deleting' ? 'Deleting…' : 'Confirm'}
          </button>
        </div>
      )}
      {status === 'error' && (
        <p role="alert" className="mt-2 text-right text-xs font-medium text-[#922d23]">
          Couldn’t delete this recipe. Try again.
        </p>
      )}
      {status === 'signed-out' && (
        <p role="alert" className="mt-2 text-right text-xs font-medium text-[#922d23]">
          Your session expired. Please log in again.
        </p>
      )}
    </div>
  );
}
