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
	/// VisualUnlockPair, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IVisualUnlockPair
	{
		/// <remarks>
		/// BaseUnlock: 'VisualUnlockAsset' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVisualUnlockAsset? BaseUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplacementUnlock: 'VisualUnlockAsset' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVisualUnlockAsset? ReplacementUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
