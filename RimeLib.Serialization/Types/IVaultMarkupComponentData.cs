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
	/// VaultMarkupComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVaultMarkupComponentData :
		IComponentData
	{
		/// <remarks>
		/// EntityData: 'VaultMarkupEntityData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IVaultMarkupEntityData? EntityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultMarkupInstances: 'VaultMarkupInstanceData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVaultMarkupInstanceData> VaultMarkupInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
