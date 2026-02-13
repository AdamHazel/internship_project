import {
  Card,
  CardDescription,
  CardHeader,
  CardFooter,
  CardTitle,
} from "@/components/ui/card";
import type { SimplePricePlanInformation } from "../../types";
import PriceChoiceButton from "./PriceChoiceButton";
import formatPrice from "@/services/formatters/formatPrice";

type PricePlanTileProps = {
  info: SimplePricePlanInformation;
  onEdit: (plan: SimplePricePlanInformation) => void;
  onDelete: (plan: SimplePricePlanInformation) => void;
};

export default function PricePlanTile({
  info,
  onEdit,
  onDelete,
}: PricePlanTileProps) {
  return (
    <Card className="flex flex-col justify-between rounded-sm">
      <CardHeader className="wrap-anywhere">
        <div className="flex items-start">
          <div>
            <CardTitle>{info.pricePlanName}</CardTitle>
            {info.pricePlanDescription && (
              <CardDescription className="mt-2">
                {info.pricePlanDescription}
              </CardDescription>
            )}
          </div>
          {info.editable ? (
            <div className="ml-auto">
              <PriceChoiceButton
                plan={info}
                onEdit={onEdit}
                onDelete={onDelete}
              />
            </div>
          ) : (
            <></>
          )}
        </div>
      </CardHeader>
      <CardFooter>
        <span className="text-sm font-medium text-stone-700">
          Price: {formatPrice(info.priceOre)} kr
        </span>
      </CardFooter>
    </Card>
  );
}
