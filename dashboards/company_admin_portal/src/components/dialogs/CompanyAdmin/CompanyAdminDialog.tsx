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
import { toast } from "sonner";
// fake info
import { mockCompanyAdmins } from "@/mockingfiles/companyAdminMocks";

interface CompanyAdminDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  mode: "create" | "edit" | "view";
  companyId?: string;
  defaultValues?: {
    id?: string;
    firstName?: string;
    lastName?: string;
    email?: string;
  };
  onSuccess?: (adminId: string) => void;
}

export function CompanyAdminDialog({
  open,
  onOpenChange,
  mode,
  companyId,
  defaultValues,
  onSuccess,
}: CompanyAdminDialogProps) {
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");

  // Reset form when dialog opens/closes or mode changes
  useEffect(() => {
    if (open && mode === "create") {
      setFirstName("");
      setLastName("");
      setEmail("");
    } else if (open && defaultValues) {
      setFirstName(defaultValues.firstName || "");
      setLastName(defaultValues.lastName || "");
      setEmail(defaultValues.email || "");
    }
  }, [open, mode, defaultValues]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    
    if (mode === "view") return;

    if (mode === "create") {
      // Replace with API call kinda like this:
      /*
       * const response = await companyAdminService.createCompanyAdmin({
       *   firstName,
       *   lastName,
       *   email,
       *   companyId
       * });
       */

      // Fake success message
      const mockAdminId = `admin-${Date.now()}`;
      const mockAdmin = {
        id: mockAdminId,
        name: `${firstName} ${lastName}`,
        email,
        companyId: companyId || "comp-1",
        companyName: "Company",
        isActive: true,
        externalId: `auth0|${Date.now()}`,
      };
      mockCompanyAdmins.push(mockAdmin);

      toast.dismiss();
      toast.success("Company admin created successfully!");
      onSuccess?.(mockAdminId);
      onOpenChange(false);
    } else if (mode === "edit") {
      // Replace with API call like this:
      /*
       * await companyAdminService.updateCompanyAdmin({
       *   id: defaultValues?.id,
       *   firstName,
       *   lastName,
       *   email
       * });
       */

      toast.dismiss();
      toast.success("Company admin updated successfully!");
      onSuccess?.(defaultValues?.id || "");
      onOpenChange(false);
    }
  };

  const getTitle = () => {
    switch (mode) {
      case "create":
        return "Add New Company Admin";
      case "edit":
        return "Edit Company Admin";
      case "view":
        return "Company Admin Details";
    }
  };

  const getDescription = () => {
    switch (mode) {
      case "create":
        return "Create a new company administrator. They will receive an invitation email.";
      case "edit":
        return "Update company admin information.";
      case "view":
        return "View detailed information about this company administrator.";
    }
  };

  const isReadOnly = mode === "view";

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-[500px]">
        <form onSubmit={handleSubmit}>
          <DialogHeader>
            <DialogTitle>{getTitle()}</DialogTitle>
            <DialogDescription>{getDescription()}</DialogDescription>
          </DialogHeader>
          <div className="grid gap-4 py-4">
            <div className="grid gap-2">
              <Label htmlFor="firstName">First Name</Label>
              <Input
                id="firstName"
                value={firstName}
                onChange={(e) => setFirstName(e.target.value)}
                placeholder="e.g. John"
                required={!isReadOnly}
                disabled={isReadOnly}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="lastName">Last Name</Label>
              <Input
                id="lastName"
                value={lastName}
                onChange={(e) => setLastName(e.target.value)}
                placeholder="e.g. Doe"
                required={!isReadOnly}
                disabled={isReadOnly}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="email">Email Address</Label>
              <Input
                id="email"
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="e.g. admin@company.com"
                required={!isReadOnly}
                disabled={isReadOnly}
              />
            </div>
            {mode === "create" && (
              <div className="text-sm text-muted-foreground bg-muted p-3 rounded-md">
                <p className="font-medium mb-1">Note:</p>
                <p>Admin will receive an invitation email with instructions.</p>
              </div>
            )}
          </div>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
            >
              {isReadOnly ? "Close" : "Cancel"}
            </Button>
            {!isReadOnly && (
              <Button type="submit">
                {mode === "create" ? "Create Admin" : "Save Changes"}
              </Button>
            )}
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
