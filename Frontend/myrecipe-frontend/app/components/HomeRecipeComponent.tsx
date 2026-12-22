import { motion } from 'motion/react';
import Image from 'next/image';
import Link from 'next/link';
import { GoArrowUpRight } from 'react-icons/go';

export interface HomeRecipe {
  id: string;
  title: string;
  description?: string;
  imageSrc: string;
  href?: string;
  unoptimized?: boolean;
}

export default function HomeRecipeComponent({
  title,
  description,
  imageSrc,
  href,
  unoptimized,
}: HomeRecipe) {
  const card = (
    <article className="flex h-full flex-col overflow-hidden rounded-3xl border border-[#dce7e1] bg-white">
      <div className="aspect-16/10 overflow-hidden bg-[#e3ebe4]">
        <motion.div
          className="relative h-full w-full"
          whileHover={{ scale: 1.045 }}
          transition={{ duration: 0.3, ease: 'easeOut' }}
        >
          <Image
            src={imageSrc}
            alt=""
            fill
            unoptimized={unoptimized}
            sizes="(min-width: 1280px) 395px, (min-width: 1024px) 33vw, (min-width: 640px) 50vw, 84vw"
            className="object-cover"
          />
        </motion.div>
      </div>

      <div className="flex flex-1 flex-col gap-2 p-5 sm:p-6">
        <h3 className="text-xl leading-snug font-semibold text-[#172d29]">
          {title}
        </h3>
        {description && (
          <p className="text-sm leading-relaxed text-[#4b615a]">
            {description}
          </p>
        )}
        {href && (
          <span className="mt-auto inline-flex w-fit items-center gap-2 pt-3 text-sm font-semibold text-[#146657] group-hover:underline group-focus-visible:underline">
            View recipe
            <GoArrowUpRight aria-hidden="true" />
          </span>
        )}
      </div>
    </article>
  );

  return href ? (
    <Link
      href={href}
      aria-label={`View recipe for ${title}`}
      className="group block h-full rounded-3xl focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-[#146657]"
    >
      {card}
    </Link>
  ) : (
    card
  );
}
