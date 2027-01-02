import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
export interface Profile {
  fullName: string;
  email: string;
  mobile: string;
}
interface Session {
  profile: Profile | null;
  passwordChanged?: boolean;
  expired?: boolean;
}
const initialState: Session = { profile: null };
const session = createSlice({
  name: 'session',
  initialState,
  reducers: {
    signedIn(state, action: PayloadAction<Profile>) {
      state.profile = action.payload;
      delete state.passwordChanged;
      delete state.expired;
    },
    passwordUpdated(state) {
      state.profile = null;
      state.passwordChanged = true;
    },
    sessionExpired(state) {
      state.profile = null;
      state.expired = true;
    },
    signedOut(state) {
      state.profile = null;
      delete state.expired;
    },
  },
});
export const { signedIn, signedOut, sessionExpired, passwordUpdated } = session.actions;
export default session.reducer;
