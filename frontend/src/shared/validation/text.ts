// The same patterns are in backend/src/DealWise.Application/Validation/TextPatterns.cs.
// Change both together.
// The two joiners (200C and 200D) are invisible characters that Indian scripts need inside words.
export const personName = /^(?:[\p{L}\p{M} .'’-]|\u200C|\u200D)*$/u;
export const placeName = /^(?:[\p{L}\p{M} .,'’&()/-]|\u200C|\u200D)*$/u;
export const addressText = /^(?:[\p{L}\p{M}\p{N} .,'‘’"“”/#&()+:;@_–-]|\u200C|\u200D)*$/u;
export const singleLine = /^\P{Cc}*$/u;
export const hasLetter = /\p{L}/u;
export const hasLetterOrNumber = /[\p{L}\p{N}]/u;

// Indian numbers are often pasted with +91 or a leading 0.
export function mobileDigits(text: string) {
  return text
    .replace(/\D/g, '')
    .replace(/^(?:0|(?:00)?91)(?=[6-9]\d{9}$)/, '')
    .slice(0, 10);
}
export const pinDigits = (text: string) => text.replace(/\D/g, '').slice(0, 6);
export const MIN_QUERY_LENGTH = 3;
export const isSearchable = (query: string) =>
  query.length >= MIN_QUERY_LENGTH && hasLetterOrNumber.test(query);
