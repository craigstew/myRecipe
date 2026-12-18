import Link from 'next/link';
import SignupForm from './components/signupForm';

export const metadata = {
  title: 'Create your account | myRecipe',
  description: 'Build a personal cookbook of your favourite seafood recipes.',
};

export default function Signup() {
  return (
    <main className="grid min-h-dvh w-full grid-rows-[auto_1fr] justify-center bg-[#f6f9f7] p-3 text-[#172d29] sm:p-5 md:grid-cols-[0.9fr_1.1fr] md:grid-rows-1 lg:grid-cols-[repeat(2,minmax(0,49rem))] lg:p-6">
      <section className="mx-auto flex w-full max-w-md flex-col justify-center px-3 py-6 sm:py-7 md:max-w-xl md:px-10 lg:px-14">
        <Link
          href="/"
          className="mb-7 inline-flex w-fit items-center gap-2 rounded-md text-sm font-semibold text-[#146657] hover:underline focus-visible:outline-2 focus-visible:outline-offset-4 sm:mb-10"
        >
          <span
            aria-hidden="true"
            className="text-xl leading-none"
          >
            &larr;
          </span>
          Back to recipes
        </Link>
        <h1 className="text-[min(8.5vw,2rem)] leading-tight font-bold tracking-[-0.04em] text-[#173c33] lg:text-[2.625rem]">
          Create your account
        </h1>
        <p className="mt-3 max-w-sm leading-relaxed text-[#4b615a]">
          Save your favourite seafood recipes and build your personal cookbook.
        </p>

        <SignupForm />
      </section>
    </main>
  );
}
