import { FormProvider, useForm, useWatch } from 'react-hook-form';
import { useDispatch } from 'react-redux';
import { zodResolver } from '@hookform/resolvers/zod';
import { isAxiosError } from 'axios';
import { Field } from '@/shared/components/Field';
import { mobileDigits } from '@/shared/validation/text';
import { signedIn, type Profile } from '@/features/authentication/sessionSlice';
import { useEndSession } from '@/features/authentication/useEndSession';
import { saveDetails } from '../api/profile';
import { detailsSchema, type Details } from '../validation/profile';
import { FormActions } from './FormActions';

type Props = { user: Profile; cancel: () => void; saved: () => void };
export function EditDetails({ user, cancel, saved }: Props) {
  const dispatch = useDispatch();
  const endSession = useEndSession();
  const form = useForm<Details>({
    mode: 'onTouched',
    resolver: zodResolver(detailsSchema),
    defaultValues: { fullName: user.fullName, mobile: user.mobile },
  });
  const { isSubmitting, errors } = form.formState;
  const [name, mobile] = useWatch({ control: form.control, name: ['fullName', 'mobile'] });
  const unchanged = name.trim() === user.fullName && mobile.trim() === user.mobile;
  async function submit(details: Details) {
    if (unchanged || isSubmitting) return;
    try {
      const updated = await saveDetails(details, user);
      dispatch(signedIn(updated));
      saved();
    } catch (error) {
      if (isAxiosError(error) && error.response?.status === 401) {
        endSession();
        return;
      }
      form.setError('root', { message: 'Couldn’t save changes. Please try again.' });
    }
  }
  return (
    <FormProvider {...form}>
      <form
        noValidate
        onSubmit={(event) => {
          void form.handleSubmit(submit)(event);
        }}
      >
        <fieldset disabled={isSubmitting} className="dw-fields">
          <Field name="fullName" label="Full name" autoComplete="name" maxLength={150} />
          <Field
            name="mobile"
            label="Mobile number"
            type="tel"
            inputMode="numeric"
            autoComplete="tel-national"
            clean={mobileDigits}
          />
          <div className="dw-wide">
            <label htmlFor="profile-email">Email address</label>
            <div className="dw-input bg-muted">
              <input type="email" id="profile-email" value={user.email} readOnly />
            </div>
            <p className="mt-2 text-sm text-muted-foreground">Your login email is read-only.</p>
          </div>
        </fieldset>
        {errors.root?.message && (
          <p role="alert" className="dw-error">
            {errors.root.message}
          </p>
        )}
        <FormActions
          cancel={cancel}
          busy={isSubmitting}
          disabled={unchanged}
          label="Save changes"
        />
      </form>
    </FormProvider>
  );
}
