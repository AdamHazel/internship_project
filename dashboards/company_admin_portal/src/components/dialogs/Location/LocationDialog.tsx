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
import { Spinner } from "@/components/ui/spinner";
import { AlertCircle } from "lucide-react";
import type { Location } from "@/mockingfiles/locationMocks";
import type { LocationAdmin } from "@/mockingfiles/locationAdminMocks";

interface LocationDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  mode: "create" | "edit" | "view";
  companyId: string;
  availableAdmins?: LocationAdmin[];
  defaultValues?: Partial<Location>;
  onSuccess?: (locationId: string) => void;
  onCreateAdmin?: () => void; // Callback to open admin creation dialog
}

export function LocationDialog({
  open,
  onOpenChange,
  mode,
  companyId,
  availableAdmins = [],
  defaultValues,
  onSuccess,
  onCreateAdmin,
}: LocationDialogProps) {
  const [name, setName] = useState(defaultValues?.name || "");
  const [address, setAddress] = useState(defaultValues?.address || "");
  const [city, setCity] = useState(defaultValues?.city || "");
  const [postalCode, setPostalCode] = useState(defaultValues?.postalCode || "");
  const [country, setCountry] = useState(defaultValues?.country || "");
  const [selectedAdminIds, setSelectedAdminIds] = useState<string[]>(
    defaultValues?.locationAdmins || []
  );
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Reset form when dialog opens with new defaultValues
  useEffect(() => {
    if (open) {
      setName(defaultValues?.name || "");
      setAddress(defaultValues?.address || "");
      setCity(defaultValues?.city || "");
      setPostalCode(defaultValues?.postalCode || "");
      setCountry(defaultValues?.country || "");
      setSelectedAdminIds(defaultValues?.locationAdmins || []);
    }
  }, [open, defaultValues]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (selectedAdminIds.length === 0 && mode === "create") {
      alert("Please assign at least one location admin");
      return;
    }

    setIsSubmitting(true);

    try {
      if (mode === "create") {
        // Replace with API call for example like this:
        /* 
        const newLocation = await locationService.createLocation({
          name,
          address,
          city,
          postalCode,
          country,
          companyId,
          adminIds: selectedAdminIds,
        });
        */
        
        // Pretend success ._.
        setTimeout(() => {
          const mockLocationId = `location-${Date.now()}`;
          onSuccess?.(mockLocationId);
          onOpenChange(false);
          setIsSubmitting(false);
          // Reset form
          setName("");
          setAddress("");
          setCity("");
          setPostalCode("");
          setCountry("");
          setSelectedAdminIds([]);
        }, 500);
      } else if (mode === "edit" && defaultValues?.id) {
        // Replace with API call like this:
        /* 
        await locationService.updateLocation(defaultValues.id, {
          name,
          address,
          city,
          postalCode,
          country,
          adminIds: selectedAdminIds,
        });
        */
        
        // unreal success
        setTimeout(() => {
          onSuccess?.(defaultValues.id!);
          onOpenChange(false);
          setIsSubmitting(false);
        }, 500);
      }
    } catch (error) {
      console.error("Error submitting location:", error);
      setIsSubmitting(false);
    }
  };

  const toggleAdmin = (adminId: string) => {
    setSelectedAdminIds(prev =>
      prev.includes(adminId)
        ? prev.filter(id => id !== adminId)
        : [...prev, adminId]
    );
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-2xl max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>
            {mode === "create" && "Create New Location"}
            {mode === "edit" && "Edit Location"}
            {mode === "view" && "View Location"}
          </DialogTitle>
          <DialogDescription>
            {mode === "create" && "Add a new location to your company."}
            {mode === "edit" && "Update location information."}
            {mode === "view" && "View location details."}
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit}>
          <div className="grid gap-4 py-4">
            <div className="grid gap-2">
              <Label htmlFor="name">Location Name</Label>
              <Input
                id="name"
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="e.g. Downtown Arcade"
                required
                disabled={mode === "view"}
              />
            </div>

            <div className="grid gap-2">
              <Label htmlFor="address">Address</Label>
              <Input
                id="address"
                value={address}
                onChange={(e) => setAddress(e.target.value)}
                placeholder="e.g. 123 Main St"
                required
                disabled={mode === "view"}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="city">City</Label>
                <Input
                  id="city"
                  value={city}
                  onChange={(e) => setCity(e.target.value)}
                  placeholder="e.g. Oslo"
                  required
                  disabled={mode === "view"}
                />
              </div>
              <div className="grid gap-2">
                <Label htmlFor="postalCode">Postal Code</Label>
                <Input
                  id="postalCode"
                  value={postalCode}
                  onChange={(e) => setPostalCode(e.target.value)}
                  placeholder="e.g. 0150"
                  required
                  disabled={mode === "view"}
                />
              </div>
            </div>

            <div className="grid gap-2">
              <Label htmlFor="country">Country</Label>
              <Input
                id="country"
                value={country}
                onChange={(e) => setCountry(e.target.value)}
                placeholder="e.g. Norway"
                required
                disabled={mode === "view"}
              />
            </div>

            {mode !== "view" && (
              <div className="grid gap-2">
                <Label>Location Admins (select at least one)</Label>
                {availableAdmins.length === 0 ? (
                  <div className="text-sm text-amber-700 dark:text-amber-300 bg-amber-50 dark:bg-amber-950/30 p-3 rounded-md flex items-start gap-2">
                    <AlertCircle className="h-4 w-4 mt-0.5 flex-shrink-0" />
                    <div>
                      <p className="font-medium">No location admins available</p>
                      <p className="text-xs mt-1">
                        You need to create a location admin first before creating a location.
                      </p>
                      {onCreateAdmin && (
                        <button
                          type="button"
                          onClick={onCreateAdmin}
                          className="text-sm font-medium hover:underline mt-2"
                        >
                          Create Location Admin →
                        </button>
                      )}
                    </div>
                  </div>
                ) : (
                  <>
                    <div className="border rounded-md p-3 max-h-48 overflow-y-auto space-y-2">
                      {availableAdmins.map((admin) => (
                        <label
                          key={admin.id}
                          className="flex items-center gap-2 p-2 hover:bg-muted rounded cursor-pointer"
                        >
                          <input
                            type="checkbox"
                            checked={selectedAdminIds.includes(admin.id)}
                            onChange={() => toggleAdmin(admin.id)}
                            className="rounded"
                          />
                          <div className="flex-1">
                            <p className="font-medium">{admin.name}</p>
                            <p className="text-sm text-muted-foreground">{admin.email}</p>
                          </div>
                        </label>
                      ))}
                    </div>
                    {onCreateAdmin && (
                      <button
                        type="button"
                        onClick={onCreateAdmin}
                        className="text-sm font-medium text-blue-600 dark:text-blue-400 hover:underline"
                      >
                        + Create new Location Admin
                      </button>
                    )}
                  </>
                )}
              </div>
            )}
          </div>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
            >
              {mode === "view" ? "Close" : "Cancel"}
            </Button>
            {mode !== "view" && (
              <Button type="submit" disabled={isSubmitting || availableAdmins.length === 0}>
                {isSubmitting && <Spinner className="mr-2 h-4 w-4" />}
                {mode === "create" ? "Create Location" : "Save Changes"}
              </Button>
            )}
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
