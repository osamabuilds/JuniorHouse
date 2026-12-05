import { classesIn, customProperties } from './scss-classes.util';

describe('scss-classes.util (design v10.5 step 1)', () => {
  it('classesIn finds plain, compound and pseudo selectors', () => {
    expect(classesIn('.a { x: 1 } .b.c:hover, .d > .e::after { y: 2 }')).toEqual(new Set(['a', 'b', 'c', 'd', 'e']));
  });

  it('classesIn looks through @media wrappers', () => {
    expect(classesIn('@media (min-width: 40rem) { .rp-x { a: b } }')).toEqual(new Set(['rp-x']));
  });

  it('classesIn ignores comments, strings and declaration values', () => {
    const src = '/* .no */ // .nope\n.yes { background: url("a.b.png"); content: ".str"; width: 1.5rem }';
    expect(classesIn(src)).toEqual(new Set(['yes']));
  });

  it('customProperties normalises case and whitespace', () => {
    const props = customProperties(':root { --Ink:  #111111 ; --a-b: 1px   2px; } // --x: 1;');
    expect(props.get('--ink')).toBe('#111111');
    expect(props.get('--a-b')).toBe('1px 2px');
  });
});
