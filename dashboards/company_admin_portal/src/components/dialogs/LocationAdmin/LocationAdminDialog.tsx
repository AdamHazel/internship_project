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
import { mockLocationAdmins } from "@/mockingfiles/locationAdminMocks";

interface LocationAdminDialogProps {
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
  onSuccess?: (adminId: string) => void;
}

export function LocationAdminDialog({
  open,
  onOpenChange,
  mode,
  companyId,
  locations = [],
  defaultValues,
  onSuccess,
}: LocationAdminDialogProps) {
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
        const newAdmin = await locationAdminService.createLocationAdmin({
          firstName,
          lastName,
          email,
          companyId,
          locationId: locationId || null,
        });
        */
        
        // Mock success - create actual admin object
        const mockAdminId = `admin-${Date.now()}`;
        const newAdmin = {
          id: mockAdminId,
          name: `${firstName} ${lastName}`,
          email,
          companyId,
          locationId: locationId || null,
          locationName: locationId ? locations.find(l => l.id === locationId)?.name : undefined,
          isActive: true,
          externalId: `auth0|${Date.now()}`,
        };
        
        // Add to mock data immediately so parent can reload list
        mockLocationAdmins.push(newAdmin);
        
        setTimeout(() => {
          onSuccess?.(mockAdminId);
          onOpenChange(false);
          setIsSubmitting(false);
        }, 500);
      } else if (mode === "edit" && defaultValues?.id) {
        // Replace with API call like this:
        /* 
        await locationAdminService.updateLocationAdmin(defaultValues.id, {
          firstName,
          lastName,
          email,
          locationId: locationId || null,
        });
        */
        
        // Mock success
        setTimeout(() => {
          onSuccess?.(defaultValues.id!);
          onOpenChange(false);
          setIsSubmitting(false);
        }, 500);
      }
    } catch (error) {
      console.error("Error submitting location admin:", error);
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
            {mode === "create" && "Create Location Admin"}
            {mode === "edit" && "Edit Location Admin"}
            {mode === "view" && "View Location Admin"}
          </DialogTitle>
          <DialogDescription>
            {mode === "create" && "Create a new location admin. They will receive an invitation email."}
            {mode === "edit" && "Update location admin information."}
            {mode === "view" && "View location admin details."}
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
              <Label htmlFor="location">Location (Optional)</Label>
              <Select
                value={locationId || undefined}
                onValueChange={(value) => setLocationId(value === "none" ? "" : value)}
                disabled={mode === "view"}
              >
                <SelectTrigger>
                  <SelectValue placeholder="No location assigned" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="none">None</SelectItem>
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
                {mode === "create" ? "Create Admin" : "Save Changes"}
              </Button>
            )}
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
