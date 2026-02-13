import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Button } from "@/components/ui/button";
import { Field, FieldGroup, FieldLabel, FieldSet } from "@/components/ui/field";

import GameTypeSelector from "./GameTypeSelector";
import getEditGameFormData from "../../../../services/EditGames/getEditGameFormData";
import GamePricePlanSelector from "./GamePricePlanSelector";
import gameUpdateHasHappenedCheck from "../../../../services/EditGames/gameUpdateHasHappenedCheck";
import useUpdateGame from "../../../../hooks/useUpdateGame";
import SupportedArcadeModesCheckboxWithDefaultValues from "./SupportedArcadeModesCheckboxWithDefaultValues";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";

import { EditGameFormNames } from "../../../../constants/edit_game_form_names";

import type { ArcadeGameInformation } from "../../../../types";
import type { AxiosError } from "axios";

type GameDetailsFormProps = {
  gameInfo: ArcadeGameInformation;
};

export default function GameDetailsForm({ gameInfo }: GameDetailsFormProps) {
  const { mutate, isPending } = useUpdateGame();

  const currentGameData = {
    [EditGameFormNames.GAME_ID]: gameInfo.id,
    [EditGameFormNames.GAME_NAME]: gameInfo.name,
    [EditGameFormNames.GAME_VERSION]: gameInfo.version,
    [EditGameFormNames.GAME_TYPE]: gameInfo.game_type,
    [EditGameFormNames.GAME_DESCRIPTION]: gameInfo.description,
    [EditGameFormNames.GAME_LOCATION]: gameInfo.location,
    [EditGameFormNames.GAME_PRICE_PLAN_ID]: gameInfo.basicPricePlanOverview.id,
    [EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES]:
      gameInfo.supported_arcade_modes,
  };

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getEditGameFormData(event);
    if (!gameUpdateHasHappenedCheck(currentGameData, submissionData)) {
      showErrorToast(
        "No changes detected. Please update the form before submitting."
      );
      return;
    }

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Game details updated successfully.");
      },
      onError: (err: unknown) => {
        const axiosError = err as AxiosError;
        showErrorToast(
          `${axiosError.response?.data}`,
          axiosError.response?.status
        );
      },
    });
  }

  return (
    <form onSubmit={handleSubmit}>
      <FieldGroup>
        <FieldSet>
          <input
            type="hidden"
            name={EditGameFormNames.GAME_ID}
            id={EditGameFormNames.GAME_ID}
            value={gameInfo.id}
          />
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-3">
              <FieldLabel htmlFor={EditGameFormNames.GAME_NAME}>
                Name of game
              </FieldLabel>
              <Input
                id={EditGameFormNames.GAME_NAME}
                name={EditGameFormNames.GAME_NAME}
                defaultValue={gameInfo.name}
                maxLength={50}
                required
              />
            </Field>
            <FieldGroup className="flex-2">
              <div className="flex gap-4">
                <Field className="flex-1">
                  <FieldLabel htmlFor={EditGameFormNames.GAME_VERSION}>
                    Version
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    id={EditGameFormNames.GAME_VERSION}
                    name={EditGameFormNames.GAME_VERSION}
                    defaultValue={gameInfo.version}
                    step="0.01"
                    required
                  />
                </Field>
                <Field className="flex-1">
                  <FieldLabel htmlFor={EditGameFormNames.GAME_TYPE}>
                    Game Type
                  </FieldLabel>
                  <GameTypeSelector
                    id={EditGameFormNames.GAME_TYPE}
                    name={EditGameFormNames.GAME_TYPE}
                    defaultValue={gameInfo.game_type}
                  />
                </Field>
              </div>
            </FieldGroup>
          </FieldGroup>
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-3">
              <FieldLabel htmlFor={EditGameFormNames.GAME_LOCATION}>
                Game Path / Location
              </FieldLabel>
              <Input
                type="url"
                id={EditGameFormNames.GAME_LOCATION}
                name={EditGameFormNames.GAME_LOCATION}
                defaultValue={gameInfo.location}
              />
            </Field>
            <Field className="flex-1">
              <FieldLabel htmlFor={EditGameFormNames.GAME_PRICE_PLAN_ID}>
                Price Plan
              </FieldLabel>
              <GamePricePlanSelector
                id={EditGameFormNames.GAME_PRICE_PLAN_ID}
                name={EditGameFormNames.GAME_PRICE_PLAN_ID}
                defaultPlan={gameInfo.basicPricePlanOverview}
              />
            </Field>
          </FieldGroup>
          <Field>
            <FieldLabel>Game Description</FieldLabel>
            <Textarea
              id={EditGameFormNames.GAME_DESCRIPTION}
              name={EditGameFormNames.GAME_DESCRIPTION}
              defaultValue={gameInfo.description}
              maxLength={500}
              required
            />
          </Field>
          <Field>
            <FieldLabel>Supported Arcade Modes</FieldLabel>
            <SupportedArcadeModesCheckboxWithDefaultValues
              name={EditGameFormNames.GAME_SUPPORTED_ARCADE_MODES}
              defaultValue={gameInfo.supported_arcade_modes}
            />
          </Field>
        </FieldSet>
        <Button
          type="submit"
          disabled={isPending}
          className="w-1/3 xl:w-1/4 ml-auto"
        >
          {isPending ? "Updating..." : "Update Game Details"}
        </Button>
      </FieldGroup>
    </form>
  );
}
