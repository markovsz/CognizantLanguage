export interface PaginatedList<T>{
    list: T[];
    page: number;
    pageSize: number;
    count: number;
};