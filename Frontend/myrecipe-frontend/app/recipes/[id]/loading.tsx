export default function Loading() {
  return (
    <main className="min-h-screen bg-[#f5f8f5] px-5 py-10 text-[#172d29] sm:px-8">
      <div className="mx-auto max-w-6xl animate-pulse">
        <div className="h-11 w-36 rounded-full bg-[#e1ebe3]" />
        <div className="mt-8 grid gap-7 md:grid-cols-2">
          <div className="aspect-[4/3] rounded-[2rem] bg-[#e1ebe3]" />
          <div className="flex flex-col justify-center gap-4 py-4">
            <div className="h-3 w-44 rounded bg-[#dce8df]" />
            <div className="h-12 w-4/5 rounded-xl bg-[#e1ebe3]" />
            <div className="h-12 w-3/5 rounded-xl bg-[#e1ebe3]" />
            <div className="h-4 w-full max-w-sm rounded bg-[#e7eee8]" />
            <div className="h-4 w-4/5 max-w-sm rounded bg-[#e7eee8]" />
          </div>
        </div>
        <p role="status" className="sr-only">
          Loading recipe…
        </p>
      </div>
    </main>
  );
}
