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
	/// WorldInstanceHierarchy, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IWorldInstanceHierarchy :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// InstanceTiers: 'InstanceTier[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IInstanceTier?> InstanceTiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
