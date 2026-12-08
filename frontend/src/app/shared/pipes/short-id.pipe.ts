import { Pipe, PipeTransform } from '@angular/core';

/** The last characters of an ID in upper case, which is easier to read out than a full GUID. */
export function shortId(id: string, length = 8): string {
  return id.replaceAll('-', '').slice(-length).toUpperCase();
}

/** Template version of {@link shortId}: `{{ order.id | shortId }}`. */
@Pipe({ name: 'shortId' })
export class ShortIdPipe implements PipeTransform {
  transform(id: string, length = 8): string {
    return shortId(id, length);
  }
}
