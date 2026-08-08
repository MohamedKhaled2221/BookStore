export interface Book {
  id: number;
  title: string;
  author?: string | null;
  isbn: string;
  category?: string | null;
  availableCopies: number;
}

// Shape sent to the API for create/update (no id)
export interface BookRequest {
  title: string;
  author?: string | null;
  isbn: string;
  category?: string | null;
  availableCopies: number;
}
