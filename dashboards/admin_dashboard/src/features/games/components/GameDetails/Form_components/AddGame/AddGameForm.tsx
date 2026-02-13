import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Button } from "@/components/ui/button";
import { Field, FieldGroup, FieldLabel, FieldSet } from "@/components/ui/field";

import GameTypeSelectorForAddGame from "./GameTypeSelectorForAddGame";
import GamePricePlanSelectorWithoutDefaultPlan from "./GamePricePlanSelectorWithoutDefaultPlan";
import getAddGameFormData from "@/features/games/services/AddGames/getAddGameFormData";
import useAddGame from "@/features/games/hooks/useAddGame";
import useAddGameForm from "@/features/games/hooks/useAddGameForm";
import SupportedArcadeModesCheckbox from "./SupportedArcadeModesCheckbox";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";

import { AddGameFormNames } from "../../../../constants/add_game_form_names";

import type { AxiosError } from "axios";
import type { ArcadeModes, GameType } from "@/features/games/types";

type AddGameFormProps = {
  closeDialog: () => void;
};

export default function AddGameForm({ closeDialog }: AddGameFormProps) {
  const { mutate, isPending } = useAddGame();
  const { formData, updateField, resetForm } = useAddGameForm();

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getAddGameFormData(
      event,
      formData[AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES] as ArcadeModes[]
    );

    if (submissionData[AddGameFormNames.GAME_PRICE_PLAN_ID] === "") {
      showErrorToast("Please select a price plan for the game.");
      return;
    }

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Game added successfully.");
        resetForm();
        closeDialog();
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

  function handleCancel(e: React.MouseEvent<HTMLButtonElement>) {
    e.preventDefault();
    resetForm();
    closeDialog();
  }

  return (
    <form onSubmit={handleSubmit}>
      <FieldGroup>
        <FieldSet>
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-3">
              <FieldLabel htmlFor={AddGameFormNames.GAME_NAME}>
                Name of game
              </FieldLabel>
              <Input
                id={AddGameFormNames.GAME_NAME}
                name={AddGameFormNames.GAME_NAME}
                placeholder="Enter game name here"
                value={formData[AddGameFormNames.GAME_NAME].toString()}
                onChange={(e) =>
                  updateField(AddGameFormNames.GAME_NAME, e.target.value)
                }
                maxLength={50}
                required
              />
            </Field>
            <FieldGroup className="flex-2">
              <div className="flex gap-4">
                <Field className="flex-1">
                  <FieldLabel htmlFor={AddGameFormNames.GAME_VERSION}>
                    Version
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    id={AddGameFormNames.GAME_VERSION}
                    name={AddGameFormNames.GAME_VERSION}
                    value={formData[AddGameFormNames.GAME_VERSION].toString()}
                    onChange={(e) =>
                      updateField(
                        AddGameFormNames.GAME_VERSION,
                        Number(e.target.value)
                      )
                    }
                    step="0.01"
                    required
                  />
                </Field>
                <Field className="flex-1">
                  <FieldLabel htmlFor={AddGameFormNames.GAME_TYPE}>
                    Game Type
                  </FieldLabel>
                  <GameTypeSelectorForAddGame
                    id={AddGameFormNames.GAME_TYPE}
                    name={AddGameFormNames.GAME_TYPE}
                    value={formData[AddGameFormNames.GAME_TYPE] as GameType}
                    onChange={(value) =>
                      updateField(AddGameFormNames.GAME_TYPE, value as GameType)
                    }
                  />
                </Field>
              </div>
            </FieldGroup>
          </FieldGroup>
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-3">
              <FieldLabel htmlFor={AddGameFormNames.GAME_LOCATION}>
                Game Path / Location
              </FieldLabel>
              <Input
                type="url"
                id={AddGameFormNames.GAME_LOCATION}
                name={AddGameFormNames.GAME_LOCATION}
                value={formData[AddGameFormNames.GAME_LOCATION].toString()}
                onChange={(e) =>
                  updateField(AddGameFormNames.GAME_LOCATION, e.target.value)
                }
                placeholder="https://example.com/game"
                required
              />
            </Field>
            <Field className="flex-1">
              <FieldLabel htmlFor={AddGameFormNames.GAME_PRICE_PLAN_ID}>
                Price Plan
              </FieldLabel>
              <GamePricePlanSelectorWithoutDefaultPlan
                id={AddGameFormNames.GAME_PRICE_PLAN_ID}
                name={AddGameFormNames.GAME_PRICE_PLAN_ID}
                value={formData[AddGameFormNames.GAME_PRICE_PLAN_ID].toString()}
                onChange={(value) =>
                  updateField(AddGameFormNames.GAME_PRICE_PLAN_ID, value)
                }
              />
            </Field>
          </FieldGroup>
          <Field>
            <FieldLabel htmlFor={AddGameFormNames.GAME_DESCRIPTION}>
              Game Description
            </FieldLabel>
            <Textarea
              id={AddGameFormNames.GAME_DESCRIPTION}
              name={AddGameFormNames.GAME_DESCRIPTION}
              placeholder="Enter a brief description of the game"
              value={formData[AddGameFormNames.GAME_DESCRIPTION].toString()}
              onChange={(e) =>
                updateField(AddGameFormNames.GAME_DESCRIPTION, e.target.value)
              }
              maxLength={500}
              required
            />
          </Field>
          <Field>
            <FieldLabel htmlFor={AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES}>
              Supported Arcade Modes
            </FieldLabel>
            <SupportedArcadeModesCheckbox
              name={AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES}
              value={
                formData[
                  AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES
                ] as ArcadeModes[]
              }
              onChange={(newValue) =>
                updateField(
                  AddGameFormNames.GAME_SUPPORTED_ARCADE_MODES,
                  newValue
                )
              }
            />
          </Field>
        </FieldSet>
        <div className="flex flex-col md:flex-row gap-6 md:justify-end">
          <Button
            disabled={isPending}
            type="submit"
            className="w-1/3 xl:w-1/4 ml-auto"
          >
            {isPending ? "Adding Game..." : "Add Game"}
          </Button>
          <Button
            variant="outline"
            disabled={isPending}
            className="w-full md:w-1/3 xl:w-1/4"
            onClick={handleCancel}
          >
            Cancel
          </Button>
        </div>
      </FieldGroup>
    </form>
  );
}
