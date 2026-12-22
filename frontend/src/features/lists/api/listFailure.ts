const byCode: Record<string, string> = {
  list_duplicate: 'Already on this list. Open the list to change the quantity.',
  list_full: 'This list is full. A list holds up to 20 products.',
};
const byStatus: Record<string, string> = {
  400: 'Check the name and budget.',
  404: 'This list no longer exists.',
  409: 'You can keep up to 20 lists.',
};

export function listFailure(error: object) {
  const { code = '', status = '' } = error as { code?: string; status?: number | string };
  return byCode[code] ?? byStatus[status] ?? 'Could not save this change. Please try again.';
}
