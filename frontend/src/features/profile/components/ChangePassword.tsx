import { FormProvider, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { isAxiosError } from 'axios';
import { useEndSession } from '@/features/authentication/useEndSession';
import { Field } from '@/shared/components/Field';
import { changePassword } from '../api/profile';
import { passwordSchema, type PasswordFields } from '../validation/profile';
import { FormActions } from './FormActions';

export function ChangePassword({ cancel }: { cancel: () => void }) {
  const endSession = useEndSession();
  const form = useForm<PasswordFields>({
    mode: 'onTouched',
    resolver: zodResolver(passwordSchema),
  });
  const { errors, isSubmitting } = form.formState;
  async function submit(data: PasswordFields) {
    if (isSubmitting) return;
    try {
      await changePassword(data);
      form.reset();
      endSession(true);
    } catch (error) {
      const status = isAxiosError(error) ? error.response?.status : undefined;
      if (status === 401) {
        endSession();
        return;
      }
      if (status === 422) {
        form.setError(
          'currentPassword',
          { message: 'Current password is incorrect.' },
          { shouldFocus: true },
        );
        return;
      }
      form.setError('root', {
        message: 'Couldn’t confirm the change. Please try logging in again.',
      });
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
        <fieldset className="dw-fields" disabled={isSubmitting}>
          <Field
            wide
            name="currentPassword"
            label="Current password"
            type="password"
            autoComplete="current-password"
          />
          <Field
            name="newPassword"
            label="New password"
            type="password"
            autoComplete="new-password"
          />
          <Field
            name="confirmPassword"
            label="Confirm new password"
            type="password"
            autoComplete="new-password"
          />
          <p className="dw-wide dw-hint">
            Use 8–128 characters with uppercase and lowercase letters, a number and a symbol.
          </p>
        </fieldset>
        <p className="rounded-xl bg-muted px-4 py-3 text-sm text-primary">
          Changing your password signs you out on all devices.
        </p>
        {errors.root?.message && (
          <p role="alert" className="dw-error">
            {errors.root.message}
          </p>
        )}
        <FormActions cancel={cancel} busy={isSubmitting} label="Update password" />
      </form>
    </FormProvider>
  );
}
