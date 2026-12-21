import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
export interface Profile {
  fullName: string;
  email: string;
}
interface Session {
  profile: Profile | null;
}
const initialState: Session = { profile: null };
const session = createSlice({
  name: 'session',
  initialState,
  reducers: {
    signedIn(state, action: PayloadAction<Profile>) {
      state.profile = action.payload;
    },
    signedOut(state) {
      state.profile = null;
    },
  },
});
export const { signedIn, signedOut } = session.actions;
export default session.reducer;
