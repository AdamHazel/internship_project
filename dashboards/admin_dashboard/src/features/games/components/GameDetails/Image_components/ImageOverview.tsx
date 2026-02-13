import { useState } from "react";
import {
  Table,
  TableHeader,
  TableHead,
  TableRow,
  TableBody,
  TableCell,
} from "@/components/ui/table";
import { Button } from "@/components/ui/button";

import ViewImageButton from "./ImageOverviewButtons/ViewImageButton";
import CopyImageUrlButton from "./ImageOverviewButtons/CopyImageUrlButton";
import DeleteImageButton from "./ImageOverviewButtons/DeleteImageButton";
import GeneralSearchbar from "@/components/searchbar/GeneralSearchbar";
import ImageUploadChoiceButton from "./ImageUploadChoiceButton";
import GameImageUploader from "./GameImageUploader";

import deriveImageNameFromUrl from "@/features/games/services/GameImages/deriveImageName";

import type {
  ArcadeGameInformation,
  ImageCategory,
} from "@/features/games/types";

type ImageOverviewImages = {
  main: string | null;
  other: string[] | null;
};

type ImageOverviewProps = {
  images: ImageOverviewImages;
  game: ArcadeGameInformation;
};

type ImageRow = {
  id: string;
  category: ImageCategory;
  url: string;
  name: string;
};

export default function ImageOverview({ images, game }: ImageOverviewProps) {
  const rows: ImageRow[] = [];

  if (images.main) {
    rows.push({
      id: images.main,
      category: "Main",
      url: images.main,
      name: deriveImageNameFromUrl(images.main),
    });
  }
  if (images.other) {
    images.other.filter(Boolean).forEach((url) => {
      rows.push({
        id: url,
        category: "Other",
        url,
        name: deriveImageNameFromUrl(url),
      });
    });
  }

  const [search, setSearch] = useState<string>("");
  const [page, setPage] = useState<number>(0);
  const pageSize = 5;

  const normalizedSearch = search.toLowerCase().trim();

  const filteredRows = normalizedSearch
    ? rows.filter((row) => {
        return row.name.toLowerCase().includes(normalizedSearch);
      })
    : rows;

  const pageCount = Math.max(1, Math.ceil(filteredRows.length / pageSize));
  const currentPage = Math.min(page, pageCount - 1);
  const start = currentPage * pageSize;
  const end = start + pageSize;
  const visibleRows = filteredRows.slice(start, end);

  const [activeUploader, setActiveUploader] = useState<ImageCategory | null>(
    null
  );

  const activateUploader = (mode: ImageCategory) => {
    setActiveUploader(mode);
  };

  return (
    <div className="space-y-3">
      {rows.length === 0 ? (
        <>
          <ImageUploadChoiceButton activate={activateUploader} />
          {activeUploader && (
            <GameImageUploader
              game={game}
              mode={activeUploader}
              onClose={() => setActiveUploader(null)}
            />
          )}
        </>
      ) : (
        <>
          <div className="flex w-full space-x-4">
            <div className="grow">
              <GeneralSearchbar
                query={search}
                setSearchQuery={setSearch}
                placeholder="Search images"
              />
            </div>
            <ImageUploadChoiceButton activate={activateUploader} />
          </div>
          {activeUploader && (
            <GameImageUploader
              game={game}
              mode={activeUploader}
              onClose={() => setActiveUploader(null)}
            />
          )}
          <div className="border rounded-md overflow-x-auto">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Category</TableHead>
                  <TableHead>Name</TableHead>
                  <TableHead>Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {visibleRows.length === 0 ? (
                  <TableRow>
                    <TableCell
                      colSpan={4}
                      className="h-24 text-center text-sm text-muted-foreground"
                    >
                      No images match your search.
                    </TableCell>
                  </TableRow>
                ) : (
                  visibleRows.map((row) => (
                    <TableRow key={row.id}>
                      <TableCell className="capitalize">
                        {row.category}
                      </TableCell>
                      <TableCell className="font-medium">{row.name}</TableCell>
                      <TableCell>
                        <div className="flex gap-2">
                          <ViewImageButton imageUrl={row.url} />
                          <CopyImageUrlButton imageUrl={row.url} />
                          <DeleteImageButton
                            imageUrl={row.url}
                            name={row.name}
                            gameId={game.id}
                          />
                        </div>
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </div>

          <div className="flex items-center justify-between gap-2 text-sm text-muted-foreground mt-2">
            <span>
              Page {currentPage + 1} of {pageCount} · {filteredRows.length}{" "}
              image{filteredRows.length === 1 ? "" : "s"}
            </span>
            <div className="flex items-center gap-2">
              <Button
                variant="outline"
                size="sm"
                onClick={() => setPage((p) => Math.max(0, p - 1))}
                disabled={currentPage === 0}
              >
                Previous
              </Button>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setPage((p) => Math.min(pageCount - 1, p + 1))}
                disabled={currentPage >= pageCount - 1}
              >
                Next
              </Button>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
