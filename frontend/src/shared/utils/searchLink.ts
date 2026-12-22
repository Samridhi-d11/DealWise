// Saved products store the name and variant label the search understands.
export function searchLink(product: string, variant: string) {
  return `/search?q=${encodeURIComponent(`${product} ${variant.replaceAll(' · ', ' ')}`.trim())}`;
}
