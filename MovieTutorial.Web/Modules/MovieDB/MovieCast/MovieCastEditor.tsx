import { EditorProps } from "@serenity-is/corelib";
import { GridEditorBase } from "@serenity-is/extensions";
import { MovieCastColumns, MovieCastRow, PersonRow } from "../../ServerTypes/MovieDB";
import { MovieCastEditDialog } from "./MovieCastEditDialog";

export class MovieCastEditor<P = {}> extends GridEditorBase<MovieCastRow, P> {
    static override [Symbol.typeInfo] = this.registerEditor("MovieTutorial.MovieDB.MovieCastEditor");

    protected override getColumnsKey() { return MovieCastColumns.columnsKey; }
    protected override getLocalTextPrefix() { return MovieCastRow.localTextPrefix; }
    protected override getDialogType() { return MovieCastEditDialog; }

    protected override getAddButtonCaption() {
        return "Add";
    }

    constructor(props: EditorProps<P>) {
        super(props);
    }

    protected override validateEntity(row: MovieCastRow, id: number) {
        if (!super.validateEntity(row, id))
            return false;

        var itemId = id ?? row[this.getIdProperty()];
        PersonRow.getLookupAsync().then(x => {
            var item = this.view?.getItemById(itemId);
            if (item) {
                item.PersonFullName = x.itemById[row.PersonId]?.FullName;
                this.view.updateItem(itemId, item);
            }
        });

        return true;
    }
}
