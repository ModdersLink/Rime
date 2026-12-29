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
	/// MenuInputActionMapping, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IMenuInputActionMapping
	{
		/// <summary>
		/// The type of MenuInputActionMapping.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Excalibur, Roboto.<br/>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// </remarks>
		public union ActionUnion(EntryInputAction, UIInputAction);

		/// <remarks>
		/// NameHash: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EntryInputAction' in Excalibur, Roboto, 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -442021152 in Excalibur, 0 in Genesis, Roboto.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRepeat: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool UseRepeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
