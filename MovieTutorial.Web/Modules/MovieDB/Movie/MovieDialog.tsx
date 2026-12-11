import { EntityDialog } from "@serenity-is/corelib";
import { MovieForm, MovieRow, MovieService } from "../../ServerTypes/MovieDB";
import { nsMovieDB } from "../../ServerTypes/Namespaces";
import "./MovieDialog.css";
import "../MovieCast/MovieCastEditor";

export class MovieDialog extends EntityDialog<MovieRow, any> {
    static override [Symbol.typeInfo] = this.registerClass(nsMovieDB);

    protected override getFormKey() { return MovieForm.formKey; }
    protected override getRowDefinition() { return MovieRow; }
    protected override getService() { return MovieService.baseUrl; }

    protected form = new MovieForm(this.idPrefix);
}
