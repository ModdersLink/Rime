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
	/// TransformProvider_FromDelegate, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface ITransformProvider_FromDelegate :
		ITransformProvider
	{
		/// <summary>
		/// The type of TransformProvider_FromDelegate.Delegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x9228761f: '_type_0x9228761f' from Glacier.<br/>
		/// TransformFromSchematics2Delegate: 'TransformFromSchematics2Delegate' from Morrison.<br/>
		/// </remarks>
		public union DelegateUnion(_type_0x9228761f, TransformFromSchematics2Delegate);

		/// <remarks>
		/// Delegate: '_type_0x9228761f' in Glacier, 'TransformFromSchematics2Delegate' in Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		DelegateUnion Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
