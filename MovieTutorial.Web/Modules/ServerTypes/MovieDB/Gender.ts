import { registerEnum } from "@serenity-is/corelib";

export enum Gender {
    Male = 1,
    Female = 2
}
registerEnum(Gender, 'MovieTutorial.MovieDB.Gender', 'MovieDB.Gender');