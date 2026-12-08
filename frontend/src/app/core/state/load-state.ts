import { computed, Signal, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, Observable, of, OperatorFunction, startWith, switchMap } from 'rxjs';
import { errorMessage } from '../api/error-message';

/** The three states every piece of loaded data can be in. Templates switch on `status`. */
export type LoadState<T> =
  { status: 'loading' } | { status: 'ready'; data: T } | { status: 'error'; message: string };

export const LOADING: LoadState<never> = { status: 'loading' };

/** Wraps a request so it emits `loading` first, then `ready` or `error`, and never errors itself. */
export function toLoadState<T>(): OperatorFunction<T, LoadState<T>> {
  return (source: Observable<T>) =>
    source.pipe(
      map((data): LoadState<T> => ({ status: 'ready', data })),
      startWith(LOADING),
      catchError((error: unknown) =>
        of<LoadState<T>>({ status: 'error', message: errorMessage(error) }),
      ),
    );
}

export interface Loader<T> {
  /** Current state of the request. */
  readonly state: Signal<LoadState<T>>;
  /** Runs the request again with the same input. */
  reload(): void;
}

/**
 * Loads data reactively: runs `load(source())` now, again whenever `source` changes, and on `reload()`.
 * Older requests are cancelled automatically. Call it from a field initializer or constructor.
 */
export function createLoader<S, T>(source: () => S, load: (input: S) => Observable<T>): Loader<T> {
  const reloads = signal(0);
  const request = computed(() => ({ input: source(), attempt: reloads() }));

  const state = toSignal(
    toObservable(request).pipe(switchMap(({ input }) => load(input).pipe(toLoadState()))),
    { initialValue: LOADING as LoadState<T> },
  );

  return { state, reload: () => reloads.update((count) => count + 1) };
}
