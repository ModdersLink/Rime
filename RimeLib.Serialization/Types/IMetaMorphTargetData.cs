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
	/// MetaMorphTargetData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMetaMorphTargetData :
		IDataContainer
	{
		/// <remarks>
		/// Targets: 'MetaMorphMeshProvider[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMetaMorphMeshProvider?> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseIndex: 'UInt32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		uint BaseIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
