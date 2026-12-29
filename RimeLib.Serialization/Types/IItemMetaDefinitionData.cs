///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ItemMetaDefinitionData, declared in Glacier, Kingston, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, PVZGW3.<br/>
	/// </remarks>
	public interface IItemMetaDefinitionData :
		IMetaDefinitionData,
		IBaseItemDefinitionData
	{
		/// <remarks>
		/// TargetContainer: 'CString' in Glacier, Kingston.<br/>
		/// Flags: AlwaysPersist | Exposed in Glacier, AlwaysPersist | Exposed | LayoutImmutable in Kingston.<br/>
		/// Default: "_inventory" in Glacier, "" in Kingston.<br/>
		/// </remarks>
		string TargetContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantityLimit: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		uint QuantityLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGlobal: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsGlobal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
