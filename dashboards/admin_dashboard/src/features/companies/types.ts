import { AddCompanyFormNames } from "./constants/add_company_form_names";
import { EditCompanyFormNames } from "./constants/edit_company_form_names";
import { AddAdminFormNames } from "./constants/add_admin_form_names";

export type Location = {
  id: string;
  name: string;
};

export type CompanyInformationWithLocations = {
  id: string;
  name: string;
  contactEmail: string;
  lastUpdatedOn: string;
  locationCount: number;
  locations: Location[];
};

export type AddCompanyFormData = {
  [AddCompanyFormNames.COMPANY_NAME]: string;
  [AddCompanyFormNames.COMPANY_CONTACT_EMAIL]: string;
};

export type EditCompanyFormData = {
  [EditCompanyFormNames.COMPANY_ID]: string;
  [EditCompanyFormNames.COMPANY_NAME]: string;
  [EditCompanyFormNames.COMPANY_CONTACT_EMAIL]: string;
};

export type AddAdminFormData = {
  [AddAdminFormNames.COMPANY_ID]: string;
  [AddAdminFormNames.ADMIN_NAME]: string;
  [AddAdminFormNames.ADMIN_EMAIL]: string;
};

export type ConnectedAdmin = {
  userId: string;
  name: string;
  email: string;
};

export type CompanyAdminsByCompany = {
  connectedAdminsByCompany: Record<string, ConnectedAdmin[]>;
};
