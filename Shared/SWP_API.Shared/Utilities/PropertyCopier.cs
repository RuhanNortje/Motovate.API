using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.UI;

namespace SWP_API.Shared.Utilities
{
    public class PropertyCopier<TDto, TEntity> where TDto : class, new()
        where TEntity : class, new()
    {
        public static TEntity MapToModel(TDto parent)
        {
            if (parent == null) return null;
            try
            {
                var child = new TEntity();
                var parentProperties = parent.GetType().GetProperties();
                var childProperties = child.GetType().GetProperties();

                foreach (var parentProperty in parentProperties)
                {
                    foreach (var childProperty in childProperties)
                    {
                        if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == childProperty.PropertyType)
                        {
                            childProperty.SetValue(child, parentProperty.GetValue(parent));
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(decimal))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double) && parentProperty.PropertyType == typeof(decimal))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double?) && childProperty.PropertyType == typeof(decimal?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double?) && parentProperty.PropertyType == typeof(decimal?))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(decimal?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double?) && parentProperty.PropertyType == typeof(decimal))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(double?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(decimal) && parentProperty.PropertyType == typeof(decimal?))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }

                    }
                }

                return child;
            }
            catch (System.Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return null;
            }
        }

        public static TDto MapToDto(TEntity parent)
        {
            if (parent == null) return null;
            try
            {
                var child = new TDto();
                var parentProperties = parent.GetType().GetProperties();
                var childProperties = child.GetType().GetProperties();

                foreach (var parentProperty in parentProperties)
                {
                    foreach (var childProperty in childProperties)
                    {
                        string MemberName = "";
                        //We need to check if we set a datamember name 
                        foreach (var customeProperties in childProperty.GetCustomAttributes(true))
                        {
                            foreach (var cusProperty in customeProperties.GetType().GetProperties())
                            {
                                if (cusProperty.Name == "FK_Class_Name")
                                {
                                    MemberName = cusProperty.GetValue(customeProperties).ToString();
                                }
                            }
                        }


                        if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == childProperty.PropertyType)
                        {
                            childProperty.SetValue(child, parentProperty.GetValue(parent));
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(decimal))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double) && parentProperty.PropertyType == typeof(decimal))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double?) && childProperty.PropertyType == typeof(decimal?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double?) && parentProperty.PropertyType == typeof(decimal?))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(decimal?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(double?) && parentProperty.PropertyType == typeof(decimal))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && parentProperty.PropertyType == typeof(double) && childProperty.PropertyType == typeof(double?))
                        {
                            decimal parentVal = Convert.ToDecimal(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        else if (parentProperty.Name == childProperty.Name && childProperty.PropertyType == typeof(decimal) && parentProperty.PropertyType == typeof(decimal?))
                        {
                            double parentVal = Convert.ToDouble(parentProperty.GetValue(parent));
                            childProperty.SetValue(child, parentVal);
                            break;
                        }
                        //needs some work still to get the sub class proprty values

                        //else if (parentProperty.Name == childProperty.Name && MemberName == parentProperty.PropertyType.FullName)
                        //{
                        //    var subParentProperties = parentProperty.GetGetMethod().ReturnType.GetProperties();
                        //    var subChildProperties = childProperty.GetGetMethod().ReturnType.GetProperties();

                        //    foreach (var fkParentProp in subParentProperties)
                        //    {
                        //        foreach (var fkChildProp in subChildProperties)
                        //        {
                        //            if (fkParentProp.Name == fkChildProp.Name && fkParentProp.PropertyType == fkChildProp.PropertyType)
                        //            {
                        //                fkChildProp.SetValue(subChildProperties, fkParentProp.GetValue(subParentProperties));
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkParentProp.PropertyType == typeof(double) && fkChildProp.PropertyType == typeof(decimal))
                        //            {
                        //                decimal parentVal = Convert.ToDecimal(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkChildProp.PropertyType == typeof(double) && fkParentProp.PropertyType == typeof(decimal))
                        //            {
                        //                double parentVal = Convert.ToDouble(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkParentProp.PropertyType == typeof(double?) && fkChildProp.PropertyType == typeof(decimal?))
                        //            {
                        //                decimal parentVal = Convert.ToDecimal(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkChildProp.PropertyType == typeof(double?) && fkParentProp.PropertyType == typeof(decimal?))
                        //            {
                        //                double parentVal = Convert.ToDouble(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkParentProp.PropertyType == typeof(double) && fkChildProp.PropertyType == typeof(decimal?))
                        //            {
                        //                decimal parentVal = Convert.ToDecimal(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkChildProp.PropertyType == typeof(double?) && fkParentProp.PropertyType == typeof(decimal))
                        //            {
                        //                double parentVal = Convert.ToDouble(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkParentProp.PropertyType == typeof(double) && fkChildProp.PropertyType == typeof(double?))
                        //            {
                        //                decimal parentVal = Convert.ToDecimal(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //            else if (fkParentProp.Name == fkChildProp.Name && fkChildProp.PropertyType == typeof(decimal) && fkParentProp.PropertyType == typeof(decimal?))
                        //            {
                        //                double parentVal = Convert.ToDouble(fkParentProp.GetValue(parentProperty));
                        //                fkChildProp.SetValue(childProperty, parentVal);
                        //                break;
                        //            }
                        //        }
                        //    }
                        //}
                    }
                }

                return child;
            }
            catch (System.Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return null;
            }
        }

    }
}
