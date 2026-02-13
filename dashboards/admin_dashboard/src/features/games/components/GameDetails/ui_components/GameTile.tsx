import { Card, CardHeader, CardFooter, CardTitle } from "@/components/ui/card";
import type { ArcadeGameInformation } from "../../../types";

import GameTypeIcon from "./GameTypeIcon";
import GameChoiceButton from "./GameChoiceButton";

import formatPrice from "@/services/formatters/formatPrice";

type GameTileProps = {
  info: ArcadeGameInformation;
  onEdit: (game: ArcadeGameInformation) => void;
  onDelete: (game: ArcadeGameInformation) => void;
};

export default function GameTile({ info, onEdit, onDelete }: GameTileProps) {
  return (
    <Card className="flex flex-col justify-between rounded-sm hover:shadow-md transition-shadow">
      <CardHeader className="wrap-anywhere">
        <div className="flex items-start">
          <CardTitle>{info.name}</CardTitle>

          <div className="ml-auto flex items-center">
            {info.game_type && <GameTypeIcon gameType={info.game_type} />}
            <GameChoiceButton game={info} onEdit={onEdit} onDelete={onDelete} />
          </div>
        </div>
      </CardHeader>
      <CardFooter>
        {info.basicPricePlanOverview.pricePlanName &&
        info.basicPricePlanOverview.priceOre >= 0 ? (
          <div className="w-full text-sm text-stone-700 ">
            <span className="font-medium">Price plan:</span>
            <span className="ml-3">
              {info.basicPricePlanOverview.pricePlanName} (
              {formatPrice(info.basicPricePlanOverview.priceOre)} kr)
            </span>
          </div>
        ) : (
          <></>
        )}
      </CardFooter>
    </Card>
  );
}
