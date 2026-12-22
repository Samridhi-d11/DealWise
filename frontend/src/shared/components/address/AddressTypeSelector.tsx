import { useFormContext } from 'react-hook-form';
import { House, BriefcaseBusiness, MapPin } from 'lucide-react';
import { types } from '@/shared/validation/address';
const icons = { Home: House, Office: BriefcaseBusiness, Other: MapPin };
export function AddressTypeSelector() {
  const { register } = useFormContext();
  return (
    <fieldset className="address-types dw-wide">
      <legend>Address type</legend>
      <div>
        {types.map((type) => {
          const Icon = icons[type];
          return (
            <label key={type}>
              <input className="sr-only" type="radio" value={type} {...register('addressType')} />
              <Icon size={17} />
              {type}
            </label>
          );
        })}
      </div>
    </fieldset>
  );
}
