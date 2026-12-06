import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { IconComponent, RpIconName } from '../icon/icon.component';

export type StateTone = 'ok' | 'warn' | 'bad' | 'info';

/**
 * One calm result page (AccountResultPages, design v10.5): a tinted icon that also says the result in words, the page's one `<h1>`,
 * one sentence and one way forward, projected as content. The sentence is a live region (`role`) so the outcome is announced.
 */
@Component({
  selector: 'rp-state',
  imports: [IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="rp-state" aria-labelledby="rp-state-h">
      <span class="rp-state__ico" [class.rp-state__ico--ok]="tone() === 'ok'" [class.rp-state__ico--warn]="tone() === 'warn'" [class.rp-state__ico--bad]="tone() === 'bad'">
        <rp-icon [name]="icon()" />
      </span>
      <h1 id="rp-state-h" class="rp-display-md">{{ heading() }}</h1>
      <p class="rp-lead" [attr.role]="tone() === 'ok' || tone() === 'info' ? 'status' : 'alert'">{{ lead() }}</p>
      <div class="rp-state__acts"><ng-content /></div>
    </section>
  `,
})
export class StateComponent {
  readonly tone = input<StateTone>('ok');
  readonly icon = input<RpIconName>('check');
  readonly heading = input.required<string>();
  readonly lead = input.required<string>();
}
