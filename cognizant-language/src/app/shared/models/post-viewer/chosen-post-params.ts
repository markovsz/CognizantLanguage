import { PostSourceType } from "../../enums/post-source-type";

export interface ChosenPostParams{
    postSourceType: PostSourceType;
    sourceUrl?: string;
    postId?: string;
};