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
	/// AlternativeVisualUnlocks, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAlternativeVisualUnlocks :
		IDataContainer
	{
		/// <remarks>
		/// Alternatives: 'VisualUnlockAsset[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IVisualUnlockAsset?> Alternatives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternativeIdentifierHash: 'UInt32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		uint AlternativeIdentifierHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
