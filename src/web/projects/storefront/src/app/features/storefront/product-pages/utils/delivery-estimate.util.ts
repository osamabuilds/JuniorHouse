import { DeliveryRule } from '../../../../shared/models/site-settings.model';

export interface DeliveryEstimate {
  readonly headline: string;
  readonly detail: string;
  readonly cities: readonly string[];
}

const days = (n: number): string => `${n} ${n === 1 ? 'day' : 'days'}`;
const span = (min: number, max: number): string => (min === max ? days(min) : `${min}-${days(max)}`);
const rs = (n: number): string => `Rs. ${n.toLocaleString('en-US')}`;

/**
 * The delivery estimate under the sizes (design system: rp-eta). Every figure is a delivery rule the business entered; nothing is invented.
 * With no city chosen it is the range over all enabled cities, with a city it is that city's own days and charge. Null when no usable rule exists. Pure.
 */
export function deliveryEstimate(rules: readonly DeliveryRule[], city: string | null): DeliveryEstimate | null {
  const usable = rules.filter((r) => r.enabled && r.minDays > 0 && r.maxDays >= r.minDays);
  if (usable.length === 0) {
    return null;
  }

  const cities = usable.map((r) => r.city);
  const chosen = city === null ? undefined : usable.find((r) => r.city === city);
  if (!chosen) {
    return {
      headline: `Delivered in ${span(Math.min(...usable.map((r) => r.minDays)), Math.max(...usable.map((r) => r.maxDays)))}`,
      detail: 'Choose your city for the charge',
      cities,
    };
  }

  const charge = chosen.charge > 0 ? `${rs(chosen.charge)} delivery` : 'Free delivery';
  const free = chosen.charge > 0 && chosen.freeOver != null ? `, free over ${rs(chosen.freeOver)}` : '';
  return { headline: `Delivered in ${span(chosen.minDays, chosen.maxDays)}`, detail: `To ${chosen.city} · ${charge}${free}`, cities };
}
