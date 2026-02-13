import { useState, useEffect } from "react";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Spinner } from "@/components/ui/spinner";
import type { Location } from "@/mockingfiles/locationMocks";

interface LocationOperatorDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  mode: "create" | "edit" | "view";
  companyId: string;
  locations?: Location[];
  defaultValues?: {
    id?: string;
    firstName?: string;
    lastName?: string;
    email?: string;
    locationId?: string;
  };
  onSuccess?: (operatorId: string) => void;
}

export function LocationOperatorDialog({
  open,
  onOpenChange,
  mode,
  companyId,
  locations = [],
  defaultValues,
  onSuccess,
}: LocationOperatorDialogProps) {
  const [firstName, setFirstName] = useState(defaultValues?.firstName || "");
  const [lastName, setLastName] = useState(defaultValues?.lastName || "");
  const [email, setEmail] = useState(defaultValues?.email || "");
  const [locationId, setLocationId] = useState(defaultValues?.locationId || "");
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Reset form when dialog opens with new defaultValues
  useEffect(() => {
    if (open) {
      setFirstName(defaultValues?.firstName || "");
      setLastName(defaultValues?.lastName || "");
      setEmail(defaultValues?.email || "");
      setLocationId(defaultValues?.locationId || "");
    }
  }, [open, defaultValues]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    try {
      if (mode === "create") {
        // Replace with API call like this:
        /* 
        const newOperator = await locationOperatorService.createLocationOperator({
          firstName,
          lastName,
          email,
          companyId,
          locationId,
        });
        */
        
        // Mock success
        setTimeout(() => {
          const mockOperatorId = `operator-${Date.now()}`;
          onSuccess?.(mockOperatorId);
          onOpenChange(false);
          setIsSubmitting(false);
        }, 500);
      } else if (mode === "edit" && defaultValues?.id) {
        // Replace with API call like this:
        /* 
        await locationOperatorService.updateLocationOperator(defaultValues.id, {
          firstName,
          lastName,
          email,
          locationId,
        });
        */
        
        // fake success:
        setTimeout(() => {
          onSuccess?.(defaultValues.id!);
          onOpenChange(false);
          setIsSubmitting(false);
        }, 500);
      }
    } catch (error) {
      console.error("Error submitting location operator:", error);
      setIsSubmitting(false);
    }
  };

  const handleClose = () => {
    onOpenChange(false);
    // Reset form on close
    setFirstName("");
    setLastName("");
    setEmail("");
    setLocationId("");
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>
            {mode === "create" && "Create Location Operator"}
            {mode === "edit" && "Edit Location Operator"}
            {mode === "view" && "View Location Operator"}
          </DialogTitle>
          <DialogDescription>
            {mode === "create" && "Create a new location operator. They will receive an invitation email."}
            {mode === "edit" && "Update location operator information."}
            {mode === "view" && "View location operator details."}
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit}>
          <div className="grid gap-4 py-4">
            <div className="grid gap-2">
              <Label htmlFor="firstName">First Name</Label>
              <Input
                id="firstName"
                value={firstName}
                onChange={(e) => setFirstName(e.target.value)}
                placeholder="e.g. John"
                required
                disabled={mode === "view"}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="lastName">Last Name</Label>
              <Input
                id="lastName"
                value={lastName}
                onChange={(e) => setLastName(e.target.value)}
                placeholder="e.g. Doe"
                required
                disabled={mode === "view"}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="email">Email Address</Label>
              <Input
                id="email"
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="e.g. john.doe@example.com"
                required
                disabled={mode === "view"}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="location">Location</Label>
              <Select
                value={locationId || undefined}
                onValueChange={setLocationId}
                disabled={mode === "view"}
                required
              >
                <SelectTrigger>
                  <SelectValue placeholder="Select location" />
                </SelectTrigger>
                <SelectContent>
                  {locations.map((location) => (
                    <SelectItem key={location.id} value={location.id}>
                      {location.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={handleClose}>
              {mode === "view" ? "Close" : "Cancel"}
            </Button>
            {mode !== "view" && (
              <Button type="submit" disabled={isSubmitting}>
                {isSubmitting && <Spinner className="mr-2 h-4 w-4" />}
                {mode === "create" ? "Create Operator" : "Save Changes"}
              </Button>
            )}
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
