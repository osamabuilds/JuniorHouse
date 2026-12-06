import { DeliveryRule } from '../../../../shared/models/site-settings.model';

/**
 * The one "free delivery over Rs. X" amount that is true for every city we deliver to, or null. A city whose delivery is already free (charge 0)
 * needs no amount; a charged city without an amount, or two charged cities with different amounts, mean no single figure is honest. Pure.
 */
export function commonFreeOver(rules: readonly DeliveryRule[]): number | null {
  const charged = rules.filter((r) => r.enabled && r.charge > 0);
  if (charged.length === 0) {
    return null;
  }

  const amounts = new Set(charged.map((r) => r.freeOver));
  const [only] = [...amounts];
  return amounts.size === 1 && only != null && only > 0 ? only : null;
}
