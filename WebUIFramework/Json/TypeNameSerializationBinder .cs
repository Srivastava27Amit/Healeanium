using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace WebUIFramework.Json
{
    public class TypeNameSerializationBinder : SerializationBinder
    {
        /// <summary>
        /// Bind to Name
        /// </summary>
        /// <param name="serializedType"></param>
        /// <param name="assemblyName"></param>
        /// <param name="typeName"></param>
        public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
        {
            assemblyName = null;
            typeName = serializedType.Name;
        }

        /// <summary>
        /// Bind to Type
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public override Type BindToType(string assemblyName, string typeName)
        {
            var assembly = Assembly.Load(assemblyName);
            if (assembly == null)
            {
                return Type.GetType(typeName, true);
            }

            return assembly.GetType(typeName, true);
        }
    }
}