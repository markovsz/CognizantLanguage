import { PaginationParams } from "../pagination-params";

export interface PostParams extends PaginationParams{
    content?: string | null;
    resourceName?: string | null;
    phraseId?: string | null;
};