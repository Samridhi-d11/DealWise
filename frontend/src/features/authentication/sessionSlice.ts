import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
export interface Profile {
  fullName: string;
  email: string;
  mobile: string;
}
interface Session {
  profile: Profile | null;
  passwordChanged?: boolean;
}
const initialState: Session = { profile: null };
const session = createSlice({
  name: 'session',
  initialState,
  reducers: {
    signedIn(state, action: PayloadAction<Profile>) {
      state.profile = action.payload;
      delete state.passwordChanged;
    },
    passwordUpdated(state) {
      state.profile = null;
      state.passwordChanged = true;
    },
    signedOut(state) {
      state.profile = null;
    },
  },
});
export const { signedIn, signedOut, passwordUpdated } = session.actions;
export default session.reducer;
