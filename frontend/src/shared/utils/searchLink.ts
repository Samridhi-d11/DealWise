export function queryLink(query: string) {
  return `/search?q=${encodeURIComponent(query)}`;
}

// Saved products store the name and variant label the search understands. The flag tells the search
// that the label is complete, so it does not ask again about a pack size or mobile network.
export function searchLink(product: string, variant: string) {
  const query = `${product} ${variant.replaceAll(' · ', ' ')}`.trim();
  return `${queryLink(query)}&saved=1`;
}
