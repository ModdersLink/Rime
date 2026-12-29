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
	/// GridMovementOverride, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IGridMovementOverride
	{
		/// <summary>
		/// The type of GridMovementOverride.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Excalibur, Roboto.<br/>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// </remarks>
		public union ActionUnion(EntryInputAction, UIInputAction);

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
		/// Source: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Destination: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -1 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int Destination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
