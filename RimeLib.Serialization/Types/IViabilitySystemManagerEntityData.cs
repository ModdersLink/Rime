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
	/// ViabilitySystemManagerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IViabilitySystemManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ViabilityData: 'ViabilitySystemData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IViabilitySystemData> ViabilityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
