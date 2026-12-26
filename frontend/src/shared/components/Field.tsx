import { useState, type ChangeEvent, type ComponentProps } from 'react';
import { Eye, EyeOff } from 'lucide-react';
import { useFormContext } from 'react-hook-form';
type Props = Pick<
  ComponentProps<'input'>,
  'placeholder' | 'autoComplete' | 'type' | 'inputMode' | 'maxLength' | 'list'
> & {
  name: string;
  label: string;
  optional?: boolean;
  wide?: boolean;
  options?: readonly string[];
  // Rewrites what is typed or pasted, such as removing letters from a phone number.
  clean?: (text: string) => string;
};
function Visibility({
  label,
  shown,
  toggle,
}: {
  label: string;
  shown: boolean;
  toggle: (value: boolean) => void;
}) {
  return (
    <button
      className="dw-eye"
      type="button"
      aria-label={(shown ? 'Hide ' : 'Show ') + label.toLowerCase()}
      onClick={() => toggle(!shown)}
    >
      {shown ? <EyeOff size={18} /> : <Eye size={18} />}
    </button>
  );
}

function Options({ values, prompt }: { values: readonly string[]; prompt: string | undefined }) {
  return (
    <>
      {prompt && <option value="">{prompt}</option>}
      {values.map((option) => (
        <option key={option}>{option}</option>
      ))}
    </>
  );
}

export function Field({ name, label, optional, wide, type, options, clean, ...props }: Props) {
  const {
    register,
    formState: { errors },
  } = useFormContext<Record<string, string>>();
  const [shown, toggle] = useState(false);
  const secret = type === 'password';
  const message = errors[name]?.message;
  const field = register(name);
  function change(event: ChangeEvent<HTMLInputElement>) {
    const { value } = event.target;
    const cleaned = clean ? clean(value) : value;
    if (cleaned !== value) event.target.value = cleaned;
    return field.onChange(event);
  }
  const control = {
    ...field,
    id: name,
    'aria-invalid': !!message,
    'aria-describedby': message ? name + '-error' : undefined,
    required: !optional,
  };
  return (
    <div className={wide ? 'dw-wide' : ''}>
      <label htmlFor={name}>
        {label} {optional && <small>(optional)</small>}
      </label>
      <div className="dw-input">
        {name === 'mobile' && <span>+91</span>}
        {options ? (
          <select {...control}>
            <Options values={options} prompt={props.placeholder} />
          </select>
        ) : (
          <input
            {...props}
            {...control}
            onChange={(event) => void change(event)}
            type={shown ? 'text' : type}
          />
        )}
        {secret && <Visibility label={label} shown={shown} toggle={toggle} />}
      </div>
      {message && (
        <p id={name + '-error'} className="dw-error">
          {message}
        </p>
      )}
    </div>
  );
}
