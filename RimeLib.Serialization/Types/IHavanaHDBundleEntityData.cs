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
	/// HavanaHDBundleEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IHavanaHDBundleEntityData :
		IEntityData
	{
		/// <remarks>
		/// BundleNames: 'CString[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<string> BundleNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentBundleName: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string ParentBundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
