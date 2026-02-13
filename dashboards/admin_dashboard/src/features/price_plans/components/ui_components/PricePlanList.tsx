import { useState } from "react";
import PricePlanTile from "./PricePlanTile";
import EditPricePlanDialog from "../EditPricePlan/EditPricePlanDialog";
import DeletePricePlanDialog from "../DeletePricePlan/DeletePricePlanDialog";

import type { SimplePricePlanInformation } from "../../types";

type PricePlanListProps = {
  plans: SimplePricePlanInformation[];
};

export default function PricePlanList({ plans }: PricePlanListProps) {
  const [editingPlan, setEditingPlan] =
    useState<SimplePricePlanInformation | null>(null);
  const [deletingPlan, setDeletingPlan] =
    useState<SimplePricePlanInformation | null>(null);

  return (
    <>
      <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-3 2xl:grid-cols-6">
        {plans.map((plan) => (
          <PricePlanTile
            key={plan.id}
            info={plan}
            onEdit={setEditingPlan}
            onDelete={setDeletingPlan}
          />
        ))}
      </div>
      <EditPricePlanDialog
        plan={editingPlan}
        open={!!editingPlan}
        onOpenChange={(open) => {
          if (!open) setEditingPlan(null);
        }}
      />
      <DeletePricePlanDialog
        plan={deletingPlan}
        open={!!deletingPlan}
        onOpenChange={(open) => {
          if (!open) setDeletingPlan(null);
        }}
      />
    </>
  );
}
