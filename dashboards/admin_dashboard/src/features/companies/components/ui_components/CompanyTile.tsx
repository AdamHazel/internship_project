import { Card, CardHeader, CardContent, CardTitle } from "@/components/ui/card";

import { formatDateTime } from "../../services/formatDateTime";
import CompanyChoiceButton from "./CompanyChoiceButton";

import type { CompanyInformationWithLocations } from "../../types";

type CompanyTileProps = {
  info: CompanyInformationWithLocations;
  onEdit: (company: CompanyInformationWithLocations) => void;
  onDelete: (company: CompanyInformationWithLocations) => void;
  onManage: (company: CompanyInformationWithLocations) => void;
};

export default function CompanyTile({
  info,
  onEdit,
  onDelete,
  onManage,
}: CompanyTileProps) {
  return (
    <Card className="flex flex-col justify-between rounded-sm hover:shadow-md transition-shadow">
      <CardHeader className="wrap-anywhere">
        <div className="flex items-start">
          <CardTitle>{info.name}</CardTitle>

          <div className="ml-auto">
            <CompanyChoiceButton
              company={info}
              onEdit={onEdit}
              onDelete={onDelete}
              onManage={onManage}
            />
          </div>
        </div>
      </CardHeader>
      <CardContent>
        <div className="text-sm text-stone-700 ">
          <div>
            <p className="font-semibold">Contact email:</p>
            <p>
              <a href={`mailto:${info.contactEmail}`}>{info.contactEmail}</a>
            </p>
          </div>
          <div className="mt-2">
            <p className="font-semibold">Details last updated:</p>
            <p>{formatDateTime(info.lastUpdatedOn)}</p>
          </div>
          <div className="mt-2">
            <p className="font-semibold">Amount of locations:</p>
            <p>{info.locations.length}</p>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}
