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
	/// DifficultyNPCTableData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDifficultyNPCTableData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Variants: 'NPCDifficultyVariant[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<INPCDifficultyVariant> Variants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumVariants: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int NumVariants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
