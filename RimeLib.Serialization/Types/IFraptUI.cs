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
	/// FraptUI, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFraptUI :
		IDataContainer
	{
		/// <remarks>
		/// TextDpiScale: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1.0 in FC25, FC26.<br/>
		/// </remarks>
		float TextDpiScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceTextDPI: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 72 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		uint SourceTextDPI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredTextDPI: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 72 in FC25, FC26, 96 in Madden25.<br/>
		/// </remarks>
		uint DesiredTextDPI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
