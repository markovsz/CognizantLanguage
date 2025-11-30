import { Resource } from "../resources/resource";

export interface Post{
  id: string;
  content: string;
  resource: Resource;
  sourceUrl: string;
};