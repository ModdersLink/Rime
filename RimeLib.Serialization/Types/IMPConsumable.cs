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
	/// MPConsumable, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPConsumable :
		IMPCardPointer
	{
		/// <remarks>
		/// UserProperties: 'MPUserProperties' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPUserProperties? UserProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatModifiers: 'MPStatModifier[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPStatModifier?> StatModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableAsset: 'Asset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAsset? ConsumableAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
