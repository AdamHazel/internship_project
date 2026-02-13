import { useState, useEffect } from "react";
import useFetchGames from "./hooks/useFetchGames";
import PageHeader from "@/components/header/PageHeader";

import GeneralSearchbar from "@/components/searchbar/GeneralSearchbar";
import AddGameButton from "./components/GameDetails/Form_components/AddGame/AddGameButton";
import GameList from "./components/GameDetails/ui_components/GameList";
import { showErrorToast } from "@/services/toaster/toaster_functions";
import { Spinner } from "@/components/ui/spinner";

import type { ArcadeGameInformation } from "./types";
import type { AxiosError } from "axios";

export default function GameScreen() {
  const { data, isLoading, isError, error, isFetching } = useFetchGames();
  const [searchQuery, setSearchQuery] = useState<string>("");

  useEffect(() => {
    if (isError && error && !isFetching) {
      const axiosError = error as AxiosError;
      showErrorToast(
        `${axiosError.response?.data}`,
        axiosError.response?.status
      );
    }
  }, [isError, error, isFetching]);

  const filteredGames: ArcadeGameInformation[] = data
    ? [...data]
        .filter((game) =>
          game.name.toLowerCase().startsWith(searchQuery.toLowerCase())
        )
        ?.sort((a, b) => new Intl.Collator().compare(a.name, b.name))
    : [];

  return (
    <div>
      <PageHeader title="Games" subtitle="Manage Cy arcade games here." />
      {isLoading || isError ? (
        <div className="flex flex-row text-muted-foreground">
          <span className="">Loading games...</span>
          <Spinner className="ml-4 size-6" />
        </div>
      ) : (
        <div className="space-y-6 mt-4">
          <div className="flex w-full space-x-4">
            <div className="grow">
              <GeneralSearchbar
                query={searchQuery}
                setSearchQuery={setSearchQuery}
                placeholder="Search games"
              />
            </div>
            <AddGameButton />
          </div>

          {filteredGames.length > 0 ? (
            <GameList games={filteredGames} />
          ) : (
            <p className="text-muted-foreground">No games found.</p>
          )}
        </div>
      )}
    </div>
  );
}
