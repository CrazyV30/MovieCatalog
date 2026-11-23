import { Comment } from "./Comment";
import { Session } from "./Session";

export interface MovieDisplay {
    id: number;
    title: string;
    description: string;
    photoPath: string;
    runtime: string;
    director: string;
    releaseYear:number;
    moviePath:string;
    genre:string;
    country:string;
    comments:Comment[];
    sessions:Session[];
}